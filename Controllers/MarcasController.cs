using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ComercialNazareth.Data.Interfaces;
using ComercialNazareth.ViewModels;

namespace ComercialNazareth.Controllers
{
    [Authorize(Roles = "ADMIN")]
    public class MarcasController : Controller
    {
        private readonly IMarcaRepository _marcaRepository;

        public MarcasController(
            IMarcaRepository marcaRepository)
        {
            _marcaRepository = marcaRepository;
        }

        
        // LISTAR
      

        [HttpGet]
        public async Task<IActionResult> Index(
            string? busqueda,
            bool? estado,
            int pagina = 1)
        {
            const int cantidadPorPagina = 8;

            if (pagina < 1)
            {
                pagina = 1;
            }

            int totalRegistros =
                await _marcaRepository.ContarMarcasAsync(
                    busqueda,
                    estado
                );

            int totalPaginas = (int)Math.Ceiling(
                totalRegistros / (double)cantidadPorPagina
            );

            if (totalPaginas > 0 &&
                pagina > totalPaginas)
            {
                pagina = totalPaginas;
            }

            var marcas =
                await _marcaRepository.ListarMarcasAsync(
                    busqueda,
                    estado,
                    pagina,
                    cantidadPorPagina
                );

            MarcaIndexViewModel viewModel = new()
            {
                Marcas = marcas,
                Busqueda = busqueda,
                Estado = estado,
                PaginaActual = pagina,
                TotalPaginas = totalPaginas,
                TotalRegistros = totalRegistros
            };

            return View(viewModel);
        }

        
        // CREAR - GET
   

        [HttpGet]
        public IActionResult Create()
        {
            return View(
                new MarcaCreateViewModel()
            );
        }

        
        // CREAR - POST
       

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            MarcaCreateViewModel viewModel)
        {
            if (!ModelState.IsValid)
            {
                return View(viewModel);
            }

            int resultado =
                await _marcaRepository
                    .RegistrarMarcaAsync(viewModel);

            if (resultado > 0)
            {
                TempData["Mensaje"] =
                    "Marca registrada correctamente.";

                return RedirectToAction(nameof(Index));
            }

            ModelState.AddModelError(
                string.Empty,
                "No se pudo registrar la marca."
            );

            return View(viewModel);
        }

    
        // DETALLE

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var marca =
                await _marcaRepository
                    .ObtenerMarcaPorIdAsync(id);

            if (marca == null)
            {
                return NotFound();
            }

            return View(marca);
        }


        // EDITAR - GET
     

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var marca =
                await _marcaRepository
                    .ObtenerMarcaParaEditarAsync(id);

            if (marca == null)
            {
                return NotFound();
            }

            return View(marca);
        }

      
        // EDITAR - POST
      

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            MarcaEditViewModel viewModel)
        {
            if (!ModelState.IsValid)
            {
                return View(viewModel);
            }

            bool resultado =
                await _marcaRepository
                    .ActualizarMarcaAsync(viewModel);

            if (resultado)
            {
                TempData["Mensaje"] =
                    "Marca actualizada correctamente.";

                return RedirectToAction(nameof(Index));
            }

            ModelState.AddModelError(
                string.Empty,
                "No se pudo actualizar la marca."
            );

            return View(viewModel);
        }

        // DESACTIVAR - GET

        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var marca =
                await _marcaRepository
                    .ObtenerMarcaPorIdAsync(id);

            if (marca == null)
            {
                return NotFound();
            }

            return View(marca);
        }

        // DESACTIVAR - POST

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(
            int id)
        {
            int resultado =
                await _marcaRepository
                    .EliminarMarcaLogicoAsync(id);

            if (resultado > 0)
            {
                TempData["Mensaje"] =
                    "Marca desactivada correctamente.";
            }
            else
            {
                TempData["Error"] =
                    "La marca no existe o ya se encuentra inactiva.";
            }

            return RedirectToAction(nameof(Index));
        }

       
        // REACTIVAR
    
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Reactivate(int id)
        {
            int resultado =
                await _marcaRepository
                    .ReactivarMarcaAsync(id);

            if (resultado > 0)
            {
                TempData["Mensaje"] =
                    "Marca reactivada correctamente.";
            }
            else
            {
                TempData["Error"] =
                    "La marca no existe o ya se encuentra activa.";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}