using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Unphu.Votaciones.Models;

[Table("Facultades", Schema = "cat")]
[Index("Nombre", Name = "UQ__Facultad__75E3EFCF3E24C4FD", IsUnique = true)]
public partial class Facultade
{
    [Key]
    public int FacultyId { get; set; }

    [StringLength(150)]
    public string Nombre { get; set; } = null!;

    [InverseProperty("Faculty")]
    public virtual ICollection<Carrera> Carreras { get; set; } = new List<Carrera>();
}
