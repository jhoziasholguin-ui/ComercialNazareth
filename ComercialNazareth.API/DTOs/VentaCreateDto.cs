namespace ComercialNazareth.API.DTOs
{
    public class VentaCreateDto
    {
        public int? IdCliente { get; set; }

        public string MetodoPago { get; set; } = string.Empty;

        public List<VentaDetalleCreateDto> Detalles { get; set; } = new();
    }

    public class VentaDetalleCreateDto
    {
        public int IdProducto { get; set; }

        public int Cantidad { get; set; }
    }
}
