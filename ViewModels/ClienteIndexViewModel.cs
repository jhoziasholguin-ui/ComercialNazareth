namespace ComercialNazareth.ViewModels
{
    public class ClienteIndexViewModel
    {
        public List<ClienteViewModel> Clientes { get; set; }
            = new();

        public string? Busqueda { get; set; }

        public bool? Estado { get; set; }

        public int PaginaActual { get; set; }

        public int TotalPaginas { get; set; }

        public int TotalRegistros { get; set; }
    }
}