using System.Threading.Tasks;

namespace Unphu.Votaciones.Services
{
    public interface ITokenService
    {
        Task<string> GenerateAndStoreOtpAsync(string email);
        Task<bool> ValidateOtpAsync(string email, string otp);
    }
}
