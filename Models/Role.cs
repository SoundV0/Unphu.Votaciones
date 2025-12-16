using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Unphu.Votaciones.Models;

[Table("Roles", Schema = "auth")]
[Index("Nombre", Name = "UQ__Roles__75E3EFCF9EFC87CF", IsUnique = true)]
public partial class Role
{
    [Key]
    public byte RoleId { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string Nombre { get; set; } = null!;

    [ForeignKey("RoleId")]
    [InverseProperty("Roles")]
    public virtual ICollection<Estudiante> Matriculas { get; set; } = new List<Estudiante>();
}
