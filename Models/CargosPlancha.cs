using System;
using System.Collections.Generic;

namespace Unphu.Votaciones.Models
{
    public partial class CargosPlancha
    {
        public int CargoId { get; set; }

        public string NombreCargo { get; set; } = null!;

        // 👇 COINCIDE CON TINYINT DE LA BD
        public byte Orden { get; set; }

        public virtual ICollection<MiembrosPlancha> MiembrosPlanchas { get; set; }
            = new List<MiembrosPlancha>();
    }
}
