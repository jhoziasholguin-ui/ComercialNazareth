using System.ComponentModel.DataAnnotations;

namespace ComercialNazareth.ViewModels
{
    public class CategoriaCreateViewModel
    {
        [Required(
            ErrorMessage = "El nombre de la categoría es obligatorio."
        )]
        [StringLength(
            100,
            ErrorMessage = "El nombre no puede superar los 100 caracteres."
        )]
        public string Nombre { get; set; } = string.Empty;
    }
}