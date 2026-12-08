namespace ComercialNazareth.ViewModels
{
    public class VentaDetailsViewModel
    {
        public int IdVenta { get; set; }

        public DateTime FechaVenta { get; set; }

        public string MetodoPago { get; set; } = string.Empty;

        public decimal Total { get; set; }

        public string Estado { get; set; } = string.Empty;

        public int? IdCliente { get; set; }

        public string Cliente { get; set; }
            = "Público general";

        public string? TipoDocumento { get; set; }

        public string? NumeroDocumento { get; set; }

        public int IdUsuario { get; set; }

        public string Usuario { get; set; } = string.Empty;

        public List<VentaDetalleViewModel> Detalles { get; set; }
            = new();
    }
}