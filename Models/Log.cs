using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Unphu.Votaciones.Models;

[Table("Logs", Schema = "audit")]
[Index("ElectionId", "EventoUtc", Name = "IX_Logs_ElectionTiempo")]
public partial class Log
{
    [Key]
    public long LogId { get; set; }

    [Precision(0)]
    public DateTime EventoUtc { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? ActorMatricula { get; set; }

    [StringLength(40)]
    [Unicode(false)]
    public string TipoEvento { get; set; } = null!;

    public long? ElectionId { get; set; }

    [StringLength(60)]
    [Unicode(false)]
    public string? Ip { get; set; }

    [StringLength(2000)]
    public string? Detalles { get; set; }

    [ForeignKey("ActorMatricula")]
    [InverseProperty("Logs")]
    public virtual Estudiante? ActorMatriculaNavigation { get; set; }

    [ForeignKey("ElectionId")]
    [InverseProperty("Logs")]
    public virtual Eleccione? Election { get; set; }
}
