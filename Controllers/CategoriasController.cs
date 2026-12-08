using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ComercialNazareth.Data.Interfaces;
using ComercialNazareth.ViewModels;

namespace ComercialNazareth.Controllers
{
    [Authorize(Roles = "ADMIN")]
    public class CategoriasController : Controller
    {
        private readonly ICategoriaRepository _categoriaRepository;

        public CategoriasController(
            ICategoriaRepository categoriaRepository)
        {
            _categoriaRepository = categoriaRepository;
        }

       
        // LISTAR
      

        [HttpGet]
        public async Task<IActionResult> Index(
            string? busqueda,
            bool? estado,
            int pagina = 1)
        {
            const int cantidadPorPagina = 5;

            if (pagina < 1)
            {
                pagina = 1;
            }

            int totalRegistros =
                await _categoriaRepository.ContarCategoriasAsync(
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

            var categorias =
                await _categoriaRepository.ListarCategoriasAsync(
                    busqueda,
                    estado,
                    pagina,
                    cantidadPorPagina
                );

            CategoriaIndexViewModel viewModel = new()
            {
                Categorias = categorias,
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
                new CategoriaCreateViewModel()
            );
        }

      
        // CREAR - POST


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            CategoriaCreateViewModel viewModel)
        {
            if (!ModelState.IsValid)
            {
                return View(viewModel);
            }

            int resultado =
                await _categoriaRepository
                    .RegistrarCategoriaAsync(viewModel);

            if (resultado > 0)
            {
                TempData["Mensaje"] =
                    "Categoría registrada correctamente.";

                return RedirectToAction(nameof(Index));
            }

            ModelState.AddModelError(
                string.Empty,
                "No se pudo registrar la categoría."
            );

            return View(viewModel);
        }

        // DETALLE
   

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var categoria =
                await _categoriaRepository
                    .ObtenerCategoriaPorIdAsync(id);

            if (categoria == null)
            {
                return NotFound();
            }

            return View(categoria);
        }

       
        // EDITAR - GET
    

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var categoria =
                await _categoriaRepository
                    .ObtenerCategoriaParaEditarAsync(id);

            if (categoria == null)
            {
                return NotFound();
            }

            return View(categoria);
        }

     
        // EDITAR - POST
   

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            CategoriaEditViewModel viewModel)
        {
            if (!ModelState.IsValid)
            {
                return View(viewModel);
            }

            bool resultado =
                await _categoriaRepository
                    .ActualizarCategoriaAsync(viewModel);

            if (resultado)
            {
                TempData["Mensaje"] =
                    "Categoría actualizada correctamente.";

                return RedirectToAction(nameof(Index));
            }

            ModelState.AddModelError(
                string.Empty,
                "No se pudo actualizar la categoría."
            );

            return View(viewModel);
        }

        // DESACTIVAR - GET

        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var categoria =
                await _categoriaRepository
                    .ObtenerCategoriaPorIdAsync(id);

            if (categoria == null)
            {
                return NotFound();
            }

            return View(categoria);
        }

      
        // DESACTIVAR - POST
       

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(
            int id)
        {
            int resultado =
                await _categoriaRepository
                    .EliminarCategoriaLogicoAsync(id);

            if (resultado > 0)
            {
                TempData["Mensaje"] =
                    "Categoría desactivada correctamente.";
            }
            else
            {
                TempData["Error"] =
                    "La categoría no existe o ya se encuentra inactiva.";
            }

            return RedirectToAction(nameof(Index));
        }

       
        // REACTIVAR

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Reactivate(int id)
        {
            int resultado =
                await _categoriaRepository
                    .ReactivarCategoriaAsync(id);

            if (resultado > 0)
            {
                TempData["Mensaje"] =
                    "Categoría reactivada correctamente.";
            }
            else
            {
                TempData["Error"] =
                    "La categoría no existe o ya se encuentra activa.";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}