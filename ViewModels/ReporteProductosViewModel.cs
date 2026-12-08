namespace ComercialNazareth.ViewModels
{
    public class ReporteProductosViewModel
    {
        public int IdProducto { get; set; }

        public string Producto { get; set; } = string.Empty;

        public int CantidadVendida { get; set; }

        public decimal TotalGenerado { get; set; }
    }
}