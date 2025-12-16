using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Unphu.Votaciones.Models;

[Table("MiembrosPlancha", Schema = "slates")]
public partial class MiembrosPlancha
{
    [Key]
    public long MiembroPlanchaId { get; set; }

    public long PlanchaId { get; set; }

    public int CargoId { get; set; }   // 🔁 Asegúrate de que sea int

    [StringLength(20)]
    [Unicode(false)]
    public string? Matricula { get; set; }

    [StringLength(200)]
    public string? NombreCompleto { get; set; }

    [ForeignKey("CargoId")]
    [InverseProperty("MiembrosPlanchas")]
    public virtual CargosPlancha Cargo { get; set; } = null!;

    [ForeignKey("PlanchaId")]
    [InverseProperty("MiembrosPlanchas")]
    public virtual Plancha Plancha { get; set; } = null!;

    [ForeignKey("Matricula")]
    [InverseProperty("MiembrosPlanchas")]
    public virtual Estudiante? MatriculaNavigation { get; set; }
}
