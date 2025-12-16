namespace Unphu.Votaciones.Models;

public class VerifyTokenRequest
{
    public string CorreoInstitucional { get; set; } = string.Empty;
    public string Token { get; set; } = string.Empty;
}
