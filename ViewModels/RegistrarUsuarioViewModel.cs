using System.ComponentModel.DataAnnotations;

namespace ComercialNazareth.Models.ViewModels
{
    public class RegistrarUsuarioViewModel
    {
        [Required]
        [Display(Name = "Nombres")]
        public string Nombres { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Apellidos")]
        public string Apellidos { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        [MinLength(6)]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Rol")]
        public int IdRol { get; set; }
    }
}