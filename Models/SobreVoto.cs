using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Unphu.Votaciones.Models;

[Table("SobreVoto", Schema = "voting")]
[Index("Matricula", "ElectionId", Name = "UX_SobreVoto_Matricula_Election", IsUnique = true)]
public partial class SobreVoto
{
    [Key]
    public Guid SobreId { get; set; }

    public long ElectionId { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string Matricula { get; set; } = null!;

    [Precision(0)]
    public DateTime EmitidoUtc { get; set; }

    [Precision(0)]
    public DateTime? ConsumidoUtc { get; set; }

    [ForeignKey("ElectionId")]
    [InverseProperty("SobreVotos")]
    public virtual Eleccione Election { get; set; } = null!;

    [ForeignKey("Matricula")]
    [InverseProperty("SobreVotos")]
    public virtual Estudiante MatriculaNavigation { get; set; } = null!;

    [InverseProperty("Sobre")]
    public virtual UrnaVoto? UrnaVoto { get; set; }
}
