namespace ComercialNazareth.ViewModels
{
    public class VentaIndexViewModel
    {
        public List<VentaViewModel> Ventas { get; set; }
            = new();

        public string? Busqueda { get; set; }

        public int PaginaActual { get; set; }

        public int TotalPaginas { get; set; }

        public int TotalRegistros { get; set; }
    }
}