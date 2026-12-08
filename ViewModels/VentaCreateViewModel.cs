using System.ComponentModel.DataAnnotations;

namespace ComercialNazareth.ViewModels
{
    public class VentaCreateViewModel
    {
        public int? IdCliente { get; set; }

        public string? ClienteNombre { get; set; }

        public string? ClienteDocumento { get; set; }

        [Required(
            ErrorMessage = "Seleccione un método de pago."
        )]
        public string MetodoPago { get; set; }
            = "EFECTIVO";

        public List<VentaDetalleCreateViewModel> Detalles { get; set; }
            = new();
    }
}