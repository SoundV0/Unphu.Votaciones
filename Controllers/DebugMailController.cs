using Microsoft.AspNetCore.Mvc;
using Unphu.Votaciones.Data;
using Unphu.Votaciones.Models;

namespace Unphu.Votaciones.Controllers
{
    [ApiController]
    [Route("api/debug-mail")]
    public class DebugMailController : ControllerBase
    {
        private readonly VotingDbContext _db;

        public DebugMailController(VotingDbContext db)
        {
            _db = db;
        }

        [HttpPost("enqueue")]
        public async Task<IActionResult> EnqueueTestMail()
        {
            var correoDestino = "tu_correo@loquesea.com";

            var outbox = new OutboxCorreo
            {
                Tipo = "DEBUG",
                ParaCorreo = correoDestino,
                Asunto = "Prueba OutboxCorreo",
                Cuerpo = "Este es un correo de prueba desde notify.OutboxCorreo.",
                Estado = "PENDIENTE",
                Intentos = 0,
                RelacionadoElectionId = null,
                Matricula = null,
                CreadoUtc = DateTime.UtcNow
            };

            _db.OutboxCorreos.Add(outbox);
            await _db.SaveChangesAsync();

            return Ok(new { success = true, outbox.NotificacionId });
        }
    }
}
