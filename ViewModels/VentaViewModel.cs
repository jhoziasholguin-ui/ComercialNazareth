namespace ComercialNazareth.ViewModels
{
    public class VentaViewModel
    {
        public int IdVenta { get; set; }

        public DateTime FechaVenta { get; set; }

        public string Cliente { get; set; } = string.Empty;

        public string? NumeroDocumento { get; set; }

        public string Usuario { get; set; } = string.Empty;

        public string MetodoPago { get; set; } = string.Empty;

        public decimal Total { get; set; }

        public string Estado { get; set; } = string.Empty;
    }
}