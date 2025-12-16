using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Unphu.Votaciones.Models;

[Table("UrnaSeleccionPlancha", Schema = "voting")]
[Index("PlanchaId", Name = "IX_UrnaSeleccionPlancha_Plancha")]
public partial class UrnaSeleccionPlancha
{
    [Key]
    public long VotoId { get; set; }

    public long PlanchaId { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string Matricula { get; set; } = null!;   // estudiante que votó

    [Precision(0)]
    public DateTime Fecha { get; set; } = DateTime.UtcNow;   // fecha del voto

    [ForeignKey("PlanchaId")]
    [InverseProperty("UrnaSeleccionPlanchas")]
    public virtual Plancha Plancha { get; set; } = null!;

    [ForeignKey("Matricula")]
    [InverseProperty("UrnaSeleccionPlanchas")] 
    public virtual Estudiante Estudiante { get; set; } = null!;
}