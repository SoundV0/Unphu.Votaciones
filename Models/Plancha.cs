using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Unphu.Votaciones.Models;

[Table("Planchas", Schema = "slates")]
[Index("ElectionId", "CareerId", "NumeroPlancha", Name = "UQ_Planchas_Numero", IsUnique = true)]
public partial class Plancha
{
    [Key]
    public long PlanchaId { get; set; }

    public long ElectionId { get; set; }

    public int CareerId { get; set; }

    [StringLength(200)]
    public string? NombrePlancha { get; set; }

    public int? NumeroPlancha { get; set; }

    [StringLength(12)]
    [Unicode(false)]
    public string Estado { get; set; } = null!;

    [ForeignKey("CareerId")]
    [InverseProperty("Planchas")]
    public virtual Carrera Career { get; set; } = null!;

    [ForeignKey("ElectionId")]
    [InverseProperty("Planchas")]
    public virtual Eleccione Election { get; set; } = null!;

    [InverseProperty("Plancha")]
    public virtual ICollection<MiembrosPlancha> MiembrosPlanchas { get; set; } = new List<MiembrosPlancha>();

    [InverseProperty("Plancha")]
    public virtual ICollection<UrnaSeleccionPlancha> UrnaSeleccionPlanchas { get; set; } = new List<UrnaSeleccionPlancha>();

    [InverseProperty("Plancha")]
    public virtual ICollection<PropuestaPlancha> PropuestasPlanchas { get; set; } = new List<PropuestaPlancha>();
}
