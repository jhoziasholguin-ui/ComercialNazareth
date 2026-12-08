using ComercialNazareth.Data.Interfaces;
using ComercialNazareth.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ComercialNazareth.Controllers;

[Authorize(Roles = "ADMIN")]
public class ProveedoresController : Controller
{
    private readonly ICompraRepository _repository;
    public ProveedoresController(ICompraRepository repository) => _repository = repository;

    public async Task<IActionResult> Index() => View(await _repository.ListarProveedoresAsync(false));
    public IActionResult Create() => View(new Proveedor());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Proveedor model)
    {
        if (string.IsNullOrWhiteSpace(model.RazonSocial)) ModelState.AddModelError(nameof(model.RazonSocial), "La razón social es obligatoria.");
        if (!ModelState.IsValid) return View(model);
        await _repository.RegistrarProveedorAsync(model);
        TempData["Mensaje"] = "Proveedor registrado.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var model = await _repository.ObtenerProveedorAsync(id);
        return model is null ? NotFound() : View(model);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(Proveedor model)
    {
        if (string.IsNullOrWhiteSpace(model.RazonSocial)) ModelState.AddModelError(nameof(model.RazonSocial), "La razón social es obligatoria.");
        if (!ModelState.IsValid) return View(model);
        await _repository.ActualizarProveedorAsync(model);
        TempData["Mensaje"] = "Proveedor actualizado.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Details(int id)
    {
        var model = await _repository.ObtenerProveedorAsync(id);
        return model is null ? NotFound() : View(model);
    }

    public async Task<IActionResult> Delete(int id)
    {
        var model = await _repository.ObtenerProveedorAsync(id);
        return model is null ? NotFound() : View(model);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        await _repository.CambiarEstadoProveedorAsync(id, false);
        TempData["Mensaje"] = "Proveedor desactivado.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Reactivate(int id)
    {
        await _repository.CambiarEstadoProveedorAsync(id, true);
        return RedirectToAction(nameof(Index));
    }
}
