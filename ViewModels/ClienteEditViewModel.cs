using System.ComponentModel.DataAnnotations;

namespace ComercialNazareth.ViewModels
{
    public class ClienteEditViewModel
    {
        public int IdCliente { get; set; }

        //[Required(ErrorMessage = "Seleccione el tipo de documento.")]
        public string TipoDocumento { get; set; } = string.Empty;

        //[Required(ErrorMessage = "El número de documento es obligatorio.")]
        //[StringLength(20)]
        public string NumeroDocumento { get; set; } = string.Empty;

        //[Required(ErrorMessage = "Los nombres son obligatorios.")]
        //[StringLength(100)]
        public string Nombres { get; set; } = string.Empty;

        //[Required(ErrorMessage = "Los apellidos son obligatorios.")]
        //[StringLength(100)]
        public string Apellidos { get; set; } = string.Empty;

        [StringLength(20)]
        public string? Telefono { get; set; }

        [EmailAddress(ErrorMessage = "Ingrese un correo válido.")]
        [StringLength(150)]
        public string? Email { get; set; }

        [StringLength(250)]
        public string? Direccion { get; set; }

        public bool Estado { get; set; }
    }
}