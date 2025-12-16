using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Unphu.Votaciones.Models;

[Keyless]
public partial class v_ConteoPlancha
{
    public long ElectionId { get; set; }

    public int CareerId { get; set; }

    public long PlanchaId { get; set; }

    public int NumeroPlancha { get; set; }

    [StringLength(200)]
    public string NombrePlancha { get; set; } = null!;

    public long? Votos { get; set; }
}
