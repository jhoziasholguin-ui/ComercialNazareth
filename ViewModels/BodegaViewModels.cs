using System.ComponentModel.DataAnnotations;
using ComercialNazareth.Models;

namespace ComercialNazareth.ViewModels;

public class ProductoAlertaViewModel
{
    public int IdProducto { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public int Stock { get; set; }
    public int StockMinimo { get; set; }
    public DateTime? FechaVencimiento { get; set; }
}

public class InventarioViewModel
{
    public List<ProductoAlertaViewModel> StockBajo { get; set; } = new();
    public List<ProductoAlertaViewModel> PorVencer { get; set; } = new();
}

public class ResumenDiarioViewModel
{
    public int VentasHoy { get; set; }
    public decimal TotalHoy { get; set; }
    public decimal ComprasDelMes { get; set; }
}

public class CompraCreateViewModel
{
    [Range(1, int.MaxValue, ErrorMessage = "Seleccione un proveedor.")]
    public int IdProveedor { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Seleccione un producto.")]
    public int IdProducto { get; set; }

    [Range(1, 100000, ErrorMessage = "La cantidad debe ser mayor que cero.")]
    public int Cantidad { get; set; } = 1;

    [Range(0.01, 999999, ErrorMessage = "El costo debe ser mayor que cero.")]
    public decimal CostoUnitario { get; set; }

    [DataType(DataType.Date)]
    public DateTime FechaCompra { get; set; } = DateTime.Today;

    [StringLength(250)]
    public string? Observacion { get; set; }

    public List<Proveedor> Proveedores { get; set; } = new();
    public List<Producto> Productos { get; set; } = new();
}

public class CompraViewModel
{
    public int IdCompra { get; set; }
    public DateTime FechaCompra { get; set; }
    public string Proveedor { get; set; } = string.Empty;
    public string Producto { get; set; } = string.Empty;
    public int Cantidad { get; set; }
    public decimal CostoUnitario { get; set; }
    public decimal Total { get; set; }
    public string? Observacion { get; set; }
}
