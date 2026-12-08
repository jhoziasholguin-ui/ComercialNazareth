namespace ComercialNazareth.Models
{
    public class Venta
    {
        public int IdVenta { get; set; }

        public int? IdCliente { get; set; }

        public int IdUsuario { get; set; }

        public DateTime FechaVenta { get; set; }

        public string MetodoPago { get; set; } = string.Empty;

        public decimal Total { get; set; }

        public string Estado { get; set; } = string.Empty;
    }
}