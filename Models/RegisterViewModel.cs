using System.ComponentModel.DataAnnotations;

namespace Unphu.Votaciones.Models
{
    public class RegisterViewModel
    {
        [Required]
        [Display(Name = "Matrícula")]
        [RegularExpression(@"^\d{2}-\d{4}$", ErrorMessage = "La matrícula debe tener el formato 00-0000.")]
        public string Matricula { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Nombre")]
        public string Nombre { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Apellido")]
        public string Apellido { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [Display(Name = "Correo institucional")]
        public string CorreoInstitucional { get; set; } = string.Empty;

        [Display(Name = "Teléfono")]
        public string? Telefono { get; set; }

        [Required]
        [Display(Name = "Carrera")]
        public int CareerId { get; set; }

        [Required]
        [DataType(DataType.Password)]
        [MinLength(6)]
        [Display(Name = "Contraseña")]
        public string Password { get; set; } = string.Empty;

        [Required]
        [DataType(DataType.Password)]
        [Compare("Password", ErrorMessage = "Las contraseñas no coinciden.")]
        [Display(Name = "Confirmar contraseña")]
        public string ConfirmPassword { get; set; } = string.Empty;
    }
}
