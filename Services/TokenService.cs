using Unphu.Votaciones.Data;
using Unphu.Votaciones.Models;
using Microsoft.EntityFrameworkCore;

namespace Unphu.Votaciones.Services
{
    public class TokenService : ITokenService
    {
        private readonly VotingDbContext _db;

        public TokenService(VotingDbContext db)
        {
            _db = db;
        }

        public async Task<string> GenerateAndStoreOtpAsync(string email)
        {
            string otp = new Random().Next(100000, 999999).ToString(); // 6 dígitos

            var correo = new OutboxCorreo
            {
                Tipo = "OTP",
                ParaCorreo = email,
                Asunto = "Código de verificación de voto",
                Cuerpo = $"Tu código para confirmar tu voto es: <b>{otp}</b>",
                Estado = "Pendiente",
                Matricula = null,
                Intentos = 0,
                CreadoUtc = DateTime.UtcNow
            };

            await _db.OutboxCorreos.AddAsync(correo);
            await _db.SaveChangesAsync();

            return otp;
        }

        public async Task<bool> ValidateOtpAsync(string email, string otp)
        {
            // si decides guardar OTP en otra tabla, ajusta aquí
            return true; // temporal
        }
    }
}
