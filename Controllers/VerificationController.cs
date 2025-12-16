using Microsoft.AspNetCore.Mvc;
using Unphu.Votaciones.Services;

namespace Unphu.Votaciones.Controllers
{
    [ApiController]
    [Route("api/verification")]
    public class VerificationController : ControllerBase
    {
        private readonly ITokenService _tokenService;

        public VerificationController(ITokenService tokenService)
        {
            _tokenService = tokenService;
        }

        [HttpPost("send-token")]
        public async Task<IActionResult> SendToken([FromBody] dynamic body)
        {
            string email = body?.email;

            if (string.IsNullOrWhiteSpace(email))
                return BadRequest("Email requerido");

            string otp = await _tokenService.GenerateAndStoreOtpAsync(email);

            return Ok(new { success = true });
        }
    }
}
