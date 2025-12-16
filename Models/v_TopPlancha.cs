using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Unphu.Votaciones.Models;

[Keyless]
public partial class v_TopPlancha
{
    public long ElectionId { get; set; }

    public int CareerId { get; set; }

    public long PlanchaId { get; set; }

    public long? Votos { get; set; }

    public long? Ranking { get; set; }
}
