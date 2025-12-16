using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Unphu.Votaciones.Models;

[Table("OutboxCorreo", Schema = "notify")]
[Index("Estado", Name = "IX_Outbox_Pendiente")]
public partial class OutboxCorreo
{
    [Key]
    public long NotificacionId { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string Tipo { get; set; } = null!;

    [StringLength(320)]
    [Unicode(false)]
    public string ParaCorreo { get; set; } = null!;

    [StringLength(200)]
    public string Asunto { get; set; } = null!;

    public string Cuerpo { get; set; } = null!;

    [StringLength(12)]
    [Unicode(false)]
    public string Estado { get; set; } = null!;

    public byte Intentos { get; set; }

    public long? RelacionadoElectionId { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? Matricula { get; set; }

    [Precision(0)]
    public DateTime CreadoUtc { get; set; }

    [Precision(0)]
    public DateTime? EnviadoUtc { get; set; }

    [StringLength(1000)]
    public string? Error { get; set; }

    [ForeignKey("Matricula")]
    [InverseProperty("OutboxCorreos")]
    public virtual Estudiante? MatriculaNavigation { get; set; }

    [ForeignKey("RelacionadoElectionId")]
    [InverseProperty("OutboxCorreos")]
    public virtual Eleccione? RelacionadoElection { get; set; }
}
