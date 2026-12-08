namespace ComercialNazareth.ViewModels
{
    public class MarcaIndexViewModel
    {
        public List<MarcaViewModel> Marcas { get; set; } = new();

        public string? Busqueda { get; set; }

        public bool? Estado { get; set; }

        public int PaginaActual { get; set; }

        public int TotalPaginas { get; set; }

        public int TotalRegistros { get; set; }
    }
}