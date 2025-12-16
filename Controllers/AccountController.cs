using System.Security.Claims;
using System.Security.Cryptography;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Unphu.Votaciones.Data;
using Unphu.Votaciones.Models;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Net;
using System.Net.Mail;


namespace Unphu.Votaciones.Controllers
{
    [Authorize]
    public class AccountController : Controller
    {
        private readonly VotingDbContext _db;

        public AccountController(VotingDbContext db)
        {
            _db = db;
        }

        // ================== REGISTRO (MVC) ==================

        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> Register()
        {
            await CargarCarrerasEnViewBag();
            return View(new RegisterViewModel());
        }

        [AllowAnonymous]
        [HttpPost]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
            {
                await CargarCarrerasEnViewBag();
                return View(model);
            }

            var carrera = await _db.Carreras
                .Include(c => c.Faculty)
                .FirstOrDefaultAsync(c => c.CareerId == model.CareerId);

            if (carrera == null)
            {
                ModelState.AddModelError(nameof(model.CareerId), "La carrera seleccionada no existe.");
                await CargarCarrerasEnViewBag();
                return View(model);
            }

            var estudianteExistente = await _db.Estudiantes
                .FirstOrDefaultAsync(e => e.Matricula == model.Matricula);

            if (estudianteExistente != null)
            {
                ModelState.AddModelError(nameof(model.Matricula), "Esta matrícula ya existe en el sistema.");
                await CargarCarrerasEnViewBag();
                return View(model);
            }

            var loginExistente = await _db.Logins
                .FirstOrDefaultAsync(l => l.Matricula == model.Matricula);

            if (loginExistente != null)
            {
                ModelState.AddModelError(string.Empty, "Esta matrícula ya tiene un usuario creado.");
                await CargarCarrerasEnViewBag();
                return View(model);
            }

            var estudiante = new Estudiante
            {
                Matricula = model.Matricula,
                Nombre = model.Nombre,
                Apellido = model.Apellido,
                CorreoInstitucional = model.CorreoInstitucional,
                Telefono = model.Telefono,
                Activo = true,
                CareerId = model.CareerId
            };

            _db.Estudiantes.Add(estudiante);

            CreatePasswordHash(model.Password, out byte[] hash, out byte[] salt);

            var login = new Login
            {
                Matricula = model.Matricula,
                ContrasenaHash = hash,
                ContrasenaSalt = salt,
                UltimoAccesoUtc = null
            };

            _db.Logins.Add(login);
            await _db.SaveChangesAsync();

            // Asignar rol automáticamente (RoleId = 2 VOTANTE)
            await _db.Database.ExecuteSqlInterpolatedAsync(
                $"INSERT INTO auth.EstudianteRoles (Matricula, RoleId) VALUES ({model.Matricula}, {2})");

            return RedirectToAction("Login");
        }

        // Helper privado
        private async Task CargarCarrerasEnViewBag()
        {
            ViewBag.Carreras = await (
                from c in _db.Carreras
                join f in _db.Facultades on c.FacultyId equals f.FacultyId
                select new SelectListItem
                {
                    Value = c.CareerId.ToString(),
                    Text = $"{c.Nombre} - {f.Nombre}"
                }
            ).ToListAsync();
        }

        // ================== LOGIN (MVC) ==================

        [AllowAnonymous]
        [HttpGet]
        public IActionResult Login(string? returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;
            return View(new LoginViewModel());
        }

        [AllowAnonymous]
        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl = null)
        {
            if (!ModelState.IsValid)
                return View(model);

            // Estudiante + carrera + facultad
            var data = await (
                from e in _db.Estudiantes
                join c in _db.Carreras on e.CareerId equals c.CareerId
                join f in _db.Facultades on c.FacultyId equals f.FacultyId
                where e.Matricula == model.Matricula && e.Activo
                select new
                {
                    Estudiante = e,
                    CarreraNombre = c.Nombre,
                    FacultadNombre = f.Nombre,
                    CareerId = c.CareerId,
                    FacultyId = f.FacultyId
                }
            ).FirstOrDefaultAsync();

            if (data == null)
            {
                ModelState.AddModelError(string.Empty, "Matrícula no encontrada o inactiva.");
                return View(model);
            }

            // Login con hash
            var login = await _db.Logins
                .FirstOrDefaultAsync(l => l.Matricula == model.Matricula);

            if (login == null)
            {
                ModelState.AddModelError(nameof(model.Matricula), "Esta matrícula no tiene usuario registrado.");
                return View(model);
            }

            if (!VerifyPassword(model.Password, login.ContrasenaHash, login.ContrasenaSalt))
            {
                ModelState.AddModelError(nameof(model.Password), "Contraseña incorrecta, inténtalo de nuevo.");
                return View(model);
            }

            // Actualizar último acceso
            login.UltimoAccesoUtc = DateTime.UtcNow;
            await _db.SaveChangesAsync();

            var e1 = data.Estudiante;

            // Claims
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, e1.Matricula),
                new Claim(ClaimTypes.Name, $"{e1.Nombre} {e1.Apellido}"),
                new Claim("CareerId", data.CareerId.ToString()),
                new Claim("CareerName", data.CarreraNombre),
                new Claim("FacultyId", data.FacultyId.ToString()),
                new Claim("FacultyName", data.FacultadNombre)
            };

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var principal = new ClaimsPrincipal(identity);

            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);

            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                return Redirect(returnUrl);

            return RedirectToAction("Index", "Planchas");
        }

        [HttpPost]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Login");
        }

        [HttpGet]
        public IActionResult QuienSoy()
        {
            var matricula = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var nombre = User.Identity?.Name;
            var careerName = User.FindFirst("CareerName")?.Value;
            var facultyName = User.FindFirst("FacultyName")?.Value;

            ViewBag.Matricula = matricula;
            ViewBag.Nombre = nombre;
            ViewBag.CareerName = careerName;
            ViewBag.FacultyName = facultyName;

            return View();
        }

        // ============= API JSON PARA REACT =============

        [AllowAnonymous]
        [HttpPost]
        [Route("api/auth/login")]
        public async Task<IActionResult> ApiLogin([FromBody] LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(new { success = false, message = "Datos inválidos." });
            }

            var data = await (
                from e in _db.Estudiantes
                join c in _db.Carreras on e.CareerId equals c.CareerId
                join f in _db.Facultades on c.FacultyId equals f.FacultyId
                where e.Matricula == model.Matricula && e.Activo
                select new
                {
                    Estudiante = e,
                    Carrera = c,
                    Facultad = f
                }
            ).FirstOrDefaultAsync();

            if (data == null)
            {
                return BadRequest(new
                {
                    success = false,
                    field = "Matricula",
                    message = "Esta matrícula no está registrada o está inactiva."
                });
            }

            var login = await _db.Logins
                .FirstOrDefaultAsync(l => l.Matricula == model.Matricula);

            if (login == null)
            {
                return BadRequest(new
                {
                    success = false,
                    field = "Matricula",
                    message = "Esta matrícula no tiene usuario creado."
                });
            }

            if (!VerifyPassword(model.Password, login.ContrasenaHash, login.ContrasenaSalt))
            {
                return BadRequest(new
                {
                    success = false,
                    field = "Password",
                    message = "Contraseña incorrecta."
                });
            }

            // Claims para la cookie
            var e1 = data.Estudiante;
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, e1.Matricula),
                new Claim(ClaimTypes.Name, $"{e1.Nombre} {e1.Apellido}"),
                new Claim("Matricula", e1.Matricula),
                new Claim("CareerId", data.Carrera.CareerId.ToString()),
                new Claim("CareerName", data.Carrera.Nombre),
                new Claim("FacultyId", data.Facultad.FacultyId.ToString()),
                new Claim("FacultyName", data.Facultad.Nombre)
            };

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var principal = new ClaimsPrincipal(identity);



            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                principal,
                new AuthenticationProperties
                {
                    IsPersistent = true,
                    ExpiresUtc = DateTimeOffset.UtcNow.AddHours(4)
                });

            login.UltimoAccesoUtc = DateTime.UtcNow;
            await _db.SaveChangesAsync();

            // Cargar roles del estudiante
            await _db.Entry(e1).Collection(e => e.Roles).LoadAsync();

            foreach (var role in e1.Roles)
            {
                if (!string.IsNullOrWhiteSpace(role.Nombre))
                {
                    claims.Add(new Claim(ClaimTypes.Role, role.Nombre.ToUpperInvariant()));
                }
            }


            //  Aquí mapeamos el nombre real de la carrera a un id para el frontend (Figma)
            var frontendCareerId = GetFrontendCareerId(data.Carrera.Nombre);

            return Ok(new
            {
                success = true,
                matricula = e1.Matricula,
                nombreCompleto = $"{e1.Nombre} {e1.Apellido}",
                careerId = data.Carrera.CareerId,
                careerName = data.Carrera.Nombre,
                facultyId = data.Facultad.FacultyId,
                facultyName = data.Facultad.Nombre,
                correoInstitucional = e1.CorreoInstitucional,
                frontendCareerId
            });
        }

        [AllowAnonymous]
        [HttpPost]
        [Route("api/auth/register")]
        public async Task<IActionResult> ApiRegister([FromBody] RegisterViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(new { success = false, message = "Datos inválidos." });
            }

            var carrera = await _db.Carreras.FirstOrDefaultAsync(c => c.CareerId == model.CareerId);
            if (carrera == null)
            {
                return BadRequest(new { success = false, field = "CareerId", message = "La carrera seleccionada no existe." });
            }

            var estudianteExistente = await _db.Estudiantes
                .FirstOrDefaultAsync(e => e.Matricula == model.Matricula);

            if (estudianteExistente != null)
            {
                return BadRequest(new { success = false, field = "Matricula", message = "Esta matrícula ya existe en el sistema." });
            }

            var loginExistente = await _db.Logins
                .FirstOrDefaultAsync(l => l.Matricula == model.Matricula);

            if (loginExistente != null)
            {
                return BadRequest(new { success = false, field = "Matricula", message = "Esta matrícula ya tiene un usuario creado." });
            }

            var estudiante = new Estudiante
            {
                Matricula = model.Matricula,
                Nombre = model.Nombre,
                Apellido = model.Apellido,
                CorreoInstitucional = model.CorreoInstitucional, 
                Telefono = model.Telefono,
                Activo = true,
                CareerId = model.CareerId
            };

            _db.Estudiantes.Add(estudiante);

            CreatePasswordHash(model.Password, out byte[] hash, out byte[] salt);

            var login = new Login
            {
                Matricula = model.Matricula,
                ContrasenaHash = hash,
                ContrasenaSalt = salt,
                UltimoAccesoUtc = null
            };

            _db.Logins.Add(login);
            await _db.SaveChangesAsync();

            // Rol votante
            await _db.Database.ExecuteSqlInterpolatedAsync(
                $"INSERT INTO auth.EstudianteRoles (Matricula, RoleId) VALUES ({model.Matricula}, {2})");

            return Ok(new { success = true, message = "Cuenta creada exitosamente. Ya puedes iniciar sesión." });
        }

        // ================== HELPERS ==================

        private static void CreatePasswordHash(string password, out byte[] hash, out byte[] salt)
        {
            using var rng = RandomNumberGenerator.Create();
            salt = new byte[16];
            rng.GetBytes(salt);

            using var pbkdf2 = new Rfc2898DeriveBytes(password, salt, 100_000, HashAlgorithmName.SHA256);
            hash = pbkdf2.GetBytes(32);
        }

        private static bool VerifyPassword(string password, byte[] storedHash, byte[]? storedSalt)
        {
            if (storedSalt == null || storedSalt.Length == 0) return false;

            using var pbkdf2 = new Rfc2898DeriveBytes(password, storedSalt, 100_000, HashAlgorithmName.SHA256);
            var hash = pbkdf2.GetBytes(32);
            return hash.SequenceEqual(storedHash);
        }

        // 👇 Nuevo helper para mapear nombre de carrera (UNPHU) al id que usa tu frontend (Figma)
        private static string GetFrontendCareerId(string nombreCarrera)
        {
            var n = nombreCarrera.ToLowerInvariant();

            if (n.Contains("medicina")) return "medicina";
            if (n.Contains("arquitect")) return "arquitectura";
            if (n.Contains("farmacia")) return "farmacia";
            if (n.Contains("odontolog")) return "odontologia";
            if (n.Contains("inform")) return "informatica";
            if (n.Contains("sistem")) return "informatica"; // por si dice "Ing. en Sistemas"
            if (n.Contains("civil")) return "ingenieria-civil";
            if (n.Contains("industrial")) return "ingenieria-industrial";
            if (n.Contains("derecho")) return "derecho";
            if (n.Contains("psicolog")) return "psicologia";
            if (n.Contains("educac")) return "educacion";
            if (n.Contains("económ") || n.Contains("econom")) return "ciencias-economicas";

            return "default";
        }
        private static string GenerarCorreoInstitucional(string nombre, string apellido, string matricula)
        {
            var inicialNombre = string.IsNullOrWhiteSpace(nombre) ? "" : nombre.Trim().Substring(0, 1).ToLower();
            var inicialApellido = string.IsNullOrWhiteSpace(apellido) ? "" : apellido.Trim().Substring(0, 1).ToLower();
            return $"{inicialNombre}{inicialApellido}{matricula}@unphu.edu.do";
        }
    }
}
