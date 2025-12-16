using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Unphu.Votaciones.Models;

[Keyless]
public partial class v_Participacion
{
    public long ElectionId { get; set; }

    public int CareerId { get; set; }

    public int? VotantesHabilitados { get; set; }

    public int VotosEmitidos { get; set; }

    [Column(TypeName = "decimal(21, 15)")]
    public decimal? ParticipacionPct { get; set; }
}
