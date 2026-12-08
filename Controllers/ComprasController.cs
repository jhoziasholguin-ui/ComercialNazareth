using ComercialNazareth.Data.Interfaces;
using ComercialNazareth.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ComercialNazareth.Controllers;

[Authorize(Roles = "ADMIN")]
public class ComprasController : Controller
{
    private readonly ICompraRepository _repository;
    public ComprasController(ICompraRepository repository) => _repository = repository;

    public async Task<IActionResult> Index() => View(await _repository.ListarComprasAsync());

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var vm = new CompraCreateViewModel();
        await CargarListas(vm);
        return View(vm);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CompraCreateViewModel vm)
    {
        if (!ModelState.IsValid) { await CargarListas(vm); return View(vm); }
        try
        {
            await _repository.RegistrarCompraAsync(vm);
            TempData["Mensaje"] = "Compra registrada y stock actualizado.";
            return RedirectToAction(nameof(Index));
        }
        catch (Exception)
        {
            ModelState.AddModelError(string.Empty, "No se pudo registrar la compra. Revisa el producto y proveedor.");
            await CargarListas(vm);
            return View(vm);
        }
    }

    private async Task CargarListas(CompraCreateViewModel vm)
    {
        vm.Proveedores = await _repository.ListarProveedoresAsync();
        vm.Productos = await _repository.ListarProductosAsync();
    }
}
