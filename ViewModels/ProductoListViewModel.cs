namespace ComercialNazareth.ViewModels
{
    public class ProductoListViewModel
    {
        public int IdProducto { get; set; }

        public string Nombre { get; set; } = string.Empty;

        public string Categoria { get; set; } = string.Empty;

        public string Marca { get; set; } = string.Empty;

        public decimal Precio { get; set; }

        public int Stock { get; set; }
        public int StockMinimo { get; set; }

        public DateTime? FechaVencimiento { get; set; }

        public bool Estado { get; set; }
        public string? Imagen { get; set; }
    }
}
