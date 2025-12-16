using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Unphu.Votaciones.Data;

namespace Unphu.Votaciones.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CarrerasController : ControllerBase
    {
        private readonly VotingDbContext _db;

        public CarrerasController(VotingDbContext db)
        {
            _db = db;
        }

        // GET: /api/carreras
        [HttpGet]
        public async Task<IActionResult> GetCarreras()
        {
            var carreras = await (
                from c in _db.Carreras
                join f in _db.Facultades on c.FacultyId equals f.FacultyId
                orderby f.Nombre, c.Nombre
                select new
                {
                    careerId = c.CareerId,
                    nombre = c.Nombre,
                    facultad = f.Nombre
                }
            ).ToListAsync();

            return Ok(carreras);
        }
    }
}
