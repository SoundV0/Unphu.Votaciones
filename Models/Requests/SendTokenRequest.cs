namespace Unphu.Votaciones.Models;

public class SendTokenRequest
{
    public string CorreoInstitucional { get; set; } = string.Empty;
    public string? Matricula { get; set; }
    public long? ElectionId { get; set; }
}
