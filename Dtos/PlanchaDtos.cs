using System.Collections.Generic;

namespace Unphu.Votaciones.Dtos
{
    public class PlanchaDto
    {
        public long PlanchaId { get; set; }
        public int NumeroPlancha { get; set; }
        public string? NombrePlancha { get; set; }

        // Color opcional, por ahora lo puedes dejar fijo en el frontend
        public string? ColorHex { get; set; }

        public List<MiembroPlanchaDto> Miembros { get; set; } = new();
        public List<PropuestaPlanchaDto> Propuestas { get; set; } = new();
    }

    public class MiembroPlanchaDto
    {
        public int CargoId { get; set; }
        public string CargoNombre { get; set; } = string.Empty;

        public string Matricula { get; set; } = string.Empty;
        public string NombreCompleto { get; set; } = string.Empty;
    }

    public class PropuestaPlanchaDto
    {
        public int Orden { get; set; }
        public string Titulo { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;
    }
}
