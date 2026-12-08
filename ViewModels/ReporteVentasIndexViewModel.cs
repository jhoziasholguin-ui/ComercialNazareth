namespace ComercialNazareth.ViewModels;

public class ReporteVentasIndexViewModel
{
    public List<ReporteVentasViewModel> Ventas { get; set; } = new();

    public int PaginaActual { get; set; }

    public int TotalPaginas { get; set; }

    public int TotalRegistros { get; set; }

    public int PageSize { get; set; } = 10;

    public decimal TotalVendido { get; set; }

    public DateTime? Desde { get; set; }

    public DateTime? Hasta { get; set; }
}