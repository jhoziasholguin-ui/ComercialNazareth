using ComercialNazareth.Data.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ComercialNazareth.Controllers;

[Authorize(Roles = "ADMIN,VENDEDOR")]
public class InventarioController : Controller
{
    private readonly ICompraRepository _repository;
    public InventarioController(ICompraRepository repository) => _repository = repository;

    public async Task<IActionResult> Index() => View(await _repository.ObtenerAlertasAsync());
}
