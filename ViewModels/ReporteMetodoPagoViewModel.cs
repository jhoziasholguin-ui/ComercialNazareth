namespace ComercialNazareth.ViewModels
{
    public class ReporteMetodoPagoViewModel
    {
        public string MetodoPago { get; set; } = string.Empty;

        public int CantidadVentas { get; set; }

        public decimal TotalGenerado { get; set; }
    }
}