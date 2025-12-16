using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Unphu.Votaciones.Data;
using Unphu.Votaciones.Models;

namespace Unphu.Votaciones.Controllers
{
    [ApiController]
    [Route("api/votaciones")]
    public class VotacionesController : ControllerBase
    {
        private readonly VotingDbContext _db;

        public VotacionesController(VotingDbContext db)
        {
            _db = db;
        }

        // Usamos el código de carrera (ej: "informatica") que ya manejas en el frontend
        public class RegistrarVotoPlanchaRequest
        {
            public long ElectionId { get; set; }
            public string CareerCode { get; set; } = null!;
            public long PlanchaId { get; set; }
        }

        [HttpPost("votar-plancha")]
        public async Task<IActionResult> VotarPlancha([FromBody] RegistrarVotoPlanchaRequest request)
        {
            // 1) Buscar la carrera real en BD usando el código
            var career = await _db.Carreras
                .FirstOrDefaultAsync(c => c.Codigo == request.CareerCode);

            if (career == null)
            {
                return BadRequest(new { success = false, message = "Carrera inválida." });
            }

            // 2) Validar que la plancha existe y pertenece a esa elección/carrera
            var plancha = await _db.Planchas
                .FirstOrDefaultAsync(p =>
                    p.PlanchaId == request.PlanchaId &&
                    p.ElectionId == request.ElectionId &&
                    p.CareerId == career.CareerId &&
                    p.Estado == "REGISTRADA");

            if (plancha == null)
            {
                return BadRequest(new { success = false, message = "Plancha inválida para esa elección/carrera." });
            }

            // 3) Registrar voto ANÓNIMO
            var voto = new VotoPlanchaAnon
            {
                ElectionId = request.ElectionId,
                CareerId = career.CareerId,
                PlanchaId = request.PlanchaId,
                CreadoUtc = DateTime.UtcNow
            };

            _db.VotosPlanchasAnon.Add(voto);
            await _db.SaveChangesAsync();

            return Ok(new { success = true });
        }

        [HttpGet("resultados-plancha")]
        public async Task<IActionResult> ResultadosPlancha(long electionId, string careerCode)
        {
            var career = await _db.Carreras
                .FirstOrDefaultAsync(c => c.Codigo == careerCode);

            if (career == null)
            {
                return BadRequest(new { success = false, message = "Carrera inválida." });
            }

            var data = await _db.VotosPlanchasAnon
                .Where(v => v.ElectionId == electionId && v.CareerId == career.CareerId)
                .GroupBy(v => v.PlanchaId)
                .Select(g => new
                {
                    PlanchaId = g.Key,
                    Total = g.Count()
                })
                .ToListAsync();

            var dict = data.ToDictionary(x => x.PlanchaId.ToString(), x => x.Total);

            return Ok(dict);
        }
    }
}
