using System.ComponentModel.DataAnnotations;

namespace Unphu.Votaciones.Models
{
    public class LoginViewModel
    {
        [Required]
        [Display(Name = "Matrícula")]
        [RegularExpression(@"^\d{2}-\d{4}$", ErrorMessage = "La matrícula debe tener el formato 00-0000.")]
        public string Matricula { get; set; } = string.Empty;

        [Required]
        [DataType(DataType.Password)]
        [Display(Name = "Contraseña")]
        public string Password { get; set; } = string.Empty;
    }
}
