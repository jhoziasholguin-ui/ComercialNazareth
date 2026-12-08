namespace ComercialNazareth.API.DTOs
{
    public class VentaDetalleDto
    {
        public int IdVenta { get; set; }

        public DateTime FechaVenta { get; set; }

        public string MetodoPago { get; set; } = string.Empty;

        public decimal Total { get; set; }

        public string Estado { get; set; } = string.Empty;

        public int? IdCliente { get; set; }

        public string? TipoDocumento { get; set; }

        public string? NumeroDocumento { get; set; }

        public string Cliente { get; set; } = string.Empty;

        public int IdUsuario { get; set; }

        public string Usuario { get; set; } = string.Empty;

        public List<VentaDetalleProductoDto> Detalles { get; set; }
            = new();
    }

    public class VentaDetalleProductoDto
    {
        public int IdDetalleVenta { get; set; }

        public int IdProducto { get; set; }

        public string Producto { get; set; } = string.Empty;

        public int Cantidad { get; set; }

        public decimal PrecioUnitario { get; set; }

        public decimal Subtotal { get; set; }
    }
}
