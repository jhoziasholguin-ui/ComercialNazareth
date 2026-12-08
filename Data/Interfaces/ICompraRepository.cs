using ComercialNazareth.Models;
using ComercialNazareth.ViewModels;

namespace ComercialNazareth.Data.Interfaces;

public interface ICompraRepository
{
    Task<List<CompraViewModel>> ListarComprasAsync();
    Task<List<Proveedor>> ListarProveedoresAsync(bool soloActivos = true);
    Task<List<Producto>> ListarProductosAsync();
    Task<int> RegistrarCompraAsync(CompraCreateViewModel compra);
    Task<InventarioViewModel> ObtenerAlertasAsync();
    Task<ResumenDiarioViewModel> ObtenerResumenDiarioAsync();
    Task<int> RegistrarProveedorAsync(Proveedor proveedor);
    Task<Proveedor?> ObtenerProveedorAsync(int id);
    Task<bool> ActualizarProveedorAsync(Proveedor proveedor);
    Task<bool> CambiarEstadoProveedorAsync(int id, bool estado);
}
