using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Unphu.Votaciones.Models;

[Table("Elecciones", Schema = "elections")]
public partial class Eleccione
{
    [Key]
    public long ElectionId { get; set; }

    [StringLength(200)]
    public string Nombre { get; set; } = null!;

    [StringLength(1000)]
    public string? Descripcion { get; set; }

    [Precision(0)]
    public DateTime AbreUtc { get; set; }

    [Precision(0)]
    public DateTime CierraUtc { get; set; }

    [StringLength(12)]
    [Unicode(false)]
    public string Estado { get; set; } = null!;

    [StringLength(500)]
    public string? ReglamentoUrl { get; set; }

    [Precision(0)]
    public DateTime CreadoUtc { get; set; }

    [InverseProperty("Election")]
    public virtual ICollection<Log> Logs { get; set; } = new List<Log>();

    [InverseProperty("RelacionadoElection")]
    public virtual ICollection<OutboxCorreo> OutboxCorreos { get; set; } = new List<OutboxCorreo>();

    [InverseProperty("Election")]
    public virtual ICollection<Plancha> Planchas { get; set; } = new List<Plancha>();

    [InverseProperty("Election")]
    public virtual ICollection<SobreVoto> SobreVotos { get; set; } = new List<SobreVoto>();

    [InverseProperty("Election")]
    public virtual ICollection<UrnaVoto> UrnaVotos { get; set; } = new List<UrnaVoto>();

    [InverseProperty("Election")]
    public virtual ICollection<VoteOtp> VoteOtps { get; set; } = new List<VoteOtp>();

    [ForeignKey("ElectionId")]
    [InverseProperty("Elections")]
    public virtual ICollection<Carrera> Careers { get; set; } = new List<Carrera>();
}
