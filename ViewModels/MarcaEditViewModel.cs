using System.ComponentModel.DataAnnotations;

namespace ComercialNazareth.ViewModels
{
    public class MarcaEditViewModel
    {
        public int IdMarca { get; set; }

        [Required(ErrorMessage = "El nombre de la marca es obligatorio.")]
        [StringLength(
            100,
            ErrorMessage = "El nombre no puede superar los 100 caracteres."
        )]
        public string Nombre { get; set; } = string.Empty;

        public bool Estado { get; set; }
    }
}