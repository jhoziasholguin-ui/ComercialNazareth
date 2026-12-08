namespace ComercialNazareth.ViewModels
{
    public class ProductoViewModel
    {
        public int IdProducto { get; set; }

        public string Nombre { get; set; } = string.Empty;

        public string? Descripcion { get; set; }

        public decimal Precio { get; set; }

        public int Stock { get; set; }
        public int StockMinimo { get; set; }

        public DateTime? FechaVencimiento { get; set; }

        public bool Estado { get; set; }

        public string Categoria { get; set; } = string.Empty;

        public string Marca { get; set; } = string.Empty;

        public string? Imagen { get; set; }

        public DateTime FechaCreacion { get; set; }

        public DateTime? FechaActualizacion { get; set; }
    }
}
