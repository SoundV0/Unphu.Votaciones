using System;
using System.Collections.Generic;

namespace Unphu.Votaciones.Models
{
    public partial class PropuestaPlancha
    {
        public long PropuestaId { get; set; }

        public long PlanchaId { get; set; }

        // 👇 COINCIDE CON TINYINT DE LA BD
        public byte Orden { get; set; }

        public string? Titulo { get; set; }

        public string? Descripcion { get; set; }

        public virtual Plancha Plancha { get; set; } = null!;
    }
}
