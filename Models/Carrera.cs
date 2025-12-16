using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Unphu.Votaciones.Models;

[Table("Carreras", Schema = "cat")]
[Index("Nombre", Name = "UQ_Carreras_Nombre", IsUnique = true)]
public partial class Carrera
{
    [Key]
    public int CareerId { get; set; }

    public int FacultyId { get; set; }

    [StringLength(150)]
    public string Nombre { get; set; } = null!;

    [StringLength(20)]
    [Unicode(false)]
    public string? Codigo { get; set; }

    [InverseProperty("Career")]
    public virtual ICollection<Estudiante> Estudiantes { get; set; } = new List<Estudiante>();

    [ForeignKey("FacultyId")]
    [InverseProperty("Carreras")]
    public virtual Facultade Faculty { get; set; } = null!;

    [InverseProperty("Career")]
    public virtual ICollection<Plancha> Planchas { get; set; } = new List<Plancha>();

    [ForeignKey("CareerId")]
    [InverseProperty("Careers")]
    public virtual ICollection<Eleccione> Elections { get; set; } = new List<Eleccione>();
}
