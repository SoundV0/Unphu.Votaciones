using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Unphu.Votaciones.Data;
using Unphu.Votaciones.Dtos;

namespace Unphu.Votaciones.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PlanchasController : ControllerBase
    {
        private readonly VotingDbContext _context;

        public PlanchasController(VotingDbContext context)
        {
            _context = context;
        }

        // GET: api/planchas
        [HttpGet]
        public async Task<ActionResult<IEnumerable<PlanchaDto>>> GetPlanchas()
        {
            var planchas = await _context.Planchas
                .Include(p => p.MiembrosPlanchas)
                    .ThenInclude(m => m.Cargo)
                .Include(p => p.PropuestasPlanchas)
                .Include(p => p.Career)
                .Include(p => p.Election)
                .AsNoTracking()
                .ToListAsync();

            var result = planchas.Select(p => new PlanchaDto
            {
                PlanchaId = p.PlanchaId,
                NumeroPlancha = p.NumeroPlancha ?? 0,
                NombrePlancha = p.NombrePlancha,
                ColorHex = "#16A34A", // puedes personalizarlo según la plancha
                Miembros = p.MiembrosPlanchas.Select(m => new MiembroPlanchaDto
                {
                    CargoId = m.CargoId,
                    CargoNombre = m.Cargo.NombreCargo,
                    Matricula = m.Matricula ?? "",
                    NombreCompleto = m.NombreCompleto ?? ""
                }).ToList(),
                Propuestas = p.PropuestasPlanchas
                    .OrderBy(pp => pp.Orden)
                    .Select(pp => new PropuestaPlanchaDto
                    {
                        Orden = pp.Orden,
                        Titulo = pp.Titulo ?? "",
                        Descripcion = pp.Descripcion ?? ""
                    }).ToList()
            });

            return Ok(result);
        }

        // GET: api/planchas/carrera/informatica
        [HttpGet("carrera/{careerCode}")]
        public async Task<ActionResult<IEnumerable<PlanchaDto>>> GetPlanchasPorCarrera(string careerCode)
        {
            var career = await _context.Carreras
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.Codigo == careerCode);

            if (career == null)
                return NotFound($"No se encontró la carrera con código {careerCode}");

            var planchas = await _context.Planchas
                .Where(p => p.CareerId == career.CareerId)
                .Include(p => p.MiembrosPlanchas)
                    .ThenInclude(m => m.Cargo)
                .Include(p => p.PropuestasPlanchas)
                .AsNoTracking()
                .ToListAsync();

            var result = planchas.Select(p => new PlanchaDto
            {
                PlanchaId = p.PlanchaId,
                NumeroPlancha = p.NumeroPlancha ?? 0,
                NombrePlancha = p.NombrePlancha,
                ColorHex = "#16A34A",
                Miembros = p.MiembrosPlanchas.Select(m => new MiembroPlanchaDto
                {
                    CargoId = m.CargoId,
                    CargoNombre = m.Cargo.NombreCargo,
                    Matricula = m.Matricula ?? "",
                    NombreCompleto = m.NombreCompleto ?? ""
                }).ToList(),
                Propuestas = p.PropuestasPlanchas
                    .OrderBy(pp => pp.Orden)
                    .Select(pp => new PropuestaPlanchaDto
                    {
                        Orden = pp.Orden,
                        Titulo = pp.Titulo ?? "",
                        Descripcion = pp.Descripcion ?? ""
                    }).ToList()
            });

            return Ok(result);
        }
    }
}