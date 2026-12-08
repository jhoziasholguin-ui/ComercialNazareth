namespace ComercialNazareth.ViewModels
{
    public class CategoriaIndexViewModel
    {
        public List<CategoriaViewModel> Categorias { get; set; }
            = new();

        public string? Busqueda { get; set; }

        public bool? Estado { get; set; }

        public int PaginaActual { get; set; }

        public int TotalPaginas { get; set; }

        public int TotalRegistros { get; set; }
    }
}