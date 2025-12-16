using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Unphu.Votaciones.Models;

[Table("Estudiantes", Schema = "auth")]
[Index("CorreoInstitucional", Name = "UQ__Estudian__24A32E06AF2988CA", IsUnique = true)]
public partial class Estudiante
{
    [Key]
    [StringLength(20)]
    [Unicode(false)]
    public string Matricula { get; set; } = null!;

    [StringLength(120)]
    public string Nombre { get; set; } = null!;

    [StringLength(120)]
    public string Apellido { get; set; } = null!;

    [StringLength(320)]
    [Unicode(false)]
    public string CorreoInstitucional
    {
        get
        {
            var inicialNombre = string.IsNullOrWhiteSpace(Nombre) ? "" : Nombre.Trim().Substring(0, 1).ToLower();
            var inicialApellido = string.IsNullOrWhiteSpace(Apellido) ? "" : Apellido.Trim().Substring(0, 1).ToLower();
            return $"{inicialNombre}{inicialApellido}{Matricula}@unphu.edu.do";
        }
        set
        {
            // Permite asignar manualmente si fuera necesario,
            // pero normalmente se calculará automáticamente.
        }
    }

    [StringLength(30)]
    [Unicode(false)]
    public string? Telefono { get; set; }

    public bool Activo { get; set; }

    public int CareerId { get; set; }

    [ForeignKey("CareerId")]
    [InverseProperty("Estudiantes")]
    public virtual Carrera Career { get; set; } = null!;

    [InverseProperty("MatriculaNavigation")]
    public virtual Login? Login { get; set; }

    [InverseProperty("ActorMatriculaNavigation")]
    public virtual ICollection<Log> Logs { get; set; } = new List<Log>();

    [InverseProperty("MatriculaNavigation")]
    public virtual ICollection<MiembrosPlancha> MiembrosPlanchas { get; set; } = new List<MiembrosPlancha>();

    [InverseProperty("MatriculaNavigation")]
    public virtual ICollection<OutboxCorreo> OutboxCorreos { get; set; } = new List<OutboxCorreo>();

    [InverseProperty("MatriculaNavigation")]
    public virtual ICollection<SobreVoto> SobreVotos { get; set; } = new List<SobreVoto>();

    public virtual ICollection<UrnaSeleccionPlancha> UrnaSeleccionPlanchas { get; set; } = new List<UrnaSeleccionPlancha>();

    [InverseProperty("MatriculaNavigation")]
    public virtual ICollection<VoteOtp> VoteOtps { get; set; } = new List<VoteOtp>();

    [ForeignKey("Matricula")]
    [InverseProperty("Matriculas")]
    public virtual ICollection<Role> Roles { get; set; } = new List<Role>();
}