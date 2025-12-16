using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Unphu.Votaciones.Models;

[Table("Login", Schema = "auth")]
public partial class Login
{
    [Key]
    [StringLength(20)]
    [Unicode(false)]
    public string Matricula { get; set; } = null!;

    [MaxLength(256)]
    public byte[] ContrasenaHash { get; set; } = null!;

    [MaxLength(128)]
    public byte[]? ContrasenaSalt { get; set; }

    [Precision(0)]
    public DateTime? UltimoAccesoUtc { get; set; }

    [ForeignKey("Matricula")]
    [InverseProperty("Login")]
    public virtual Estudiante MatriculaNavigation { get; set; } = null!;
}
