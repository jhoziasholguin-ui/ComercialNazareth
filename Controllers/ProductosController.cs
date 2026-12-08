using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ComercialNazareth.Data.Interfaces;
using ComercialNazareth.Models;
using ComercialNazareth.ViewModels;

namespace ComercialNazareth.Controllers
{
    [Authorize(Roles = "ADMIN,VENDEDOR")]
    public class ProductosController : Controller
    {
        private const long MaximoImagenBytes = 90L * 1024;
        private readonly IProductoRepository _productoRepository;
        private readonly IWebHostEnvironment _environment;

        public ProductosController(
            IProductoRepository productoRepository,
            IWebHostEnvironment environment)
        {
            _productoRepository = productoRepository;
            _environment = environment;
        }

        
        // LISTAR PRODUCTOS
    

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
                await _productoRepository.ContarProductosAsync(
                    busqueda,
                    estado
                );

            int totalPaginas = (int)Math.Ceiling(
                totalRegistros / (double)cantidadPorPagina
            );

            if (totalPaginas > 0 && pagina > totalPaginas)
            {
                pagina = totalPaginas;
            }

            var productos =
                await _productoRepository.ListarProductosAsync(
                    busqueda,
                    estado,
                    pagina,
                    cantidadPorPagina
                );

            ProductoIndexViewModel viewModel = new()
            {
                Productos = productos,
                Busqueda = busqueda,
                Estado = estado,
                PaginaActual = pagina,
                TotalPaginas = totalPaginas,
                TotalRegistros = totalRegistros
            };

            return View(viewModel);
        }


        // CREAR PRODUCTO - GET

        [Authorize(Roles = "ADMIN")]
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            ProductoCreateViewModel viewModel = new()
            {
                Categorias =
                    await _productoRepository.ListarCategoriasAsync(),

                Marcas =
                    await _productoRepository.ListarMarcasAsync(),

                Estado = true
            };

            return View(viewModel);
        }


        // CREAR PRODUCTO - POST

        [Authorize(Roles = "ADMIN")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        [RequestSizeLimit(52428800)]
        [RequestFormLimits(MultipartBodyLengthLimit = 52428800)]
        public async Task<IActionResult> Create(
            ProductoCreateViewModel viewModel)
        {
            ValidarImagen(
                viewModel.ArchivoImagen,
                "ArchivoImagen"
            );

            if (!ModelState.IsValid)
            {
                await CargarCombosCreateAsync(viewModel);

                return View(viewModel);
            }

            string? rutaImagen = null;

            if (viewModel.ArchivoImagen != null)
            {
                rutaImagen =
                    await GuardarImagenAsync(
                        viewModel.ArchivoImagen
                    );
            }

            Producto producto = new()
            {
                Nombre = viewModel.Nombre,
                Descripcion = viewModel.Descripcion,
                Precio = viewModel.Precio,
                Stock = viewModel.Stock,
                StockMinimo = viewModel.StockMinimo,
                FechaVencimiento = viewModel.FechaVencimiento,
                Estado = viewModel.Estado,
                IdCategoria = viewModel.IdCategoria,
                IdMarca = viewModel.IdMarca,
                Imagen = rutaImagen
            };

            int resultado =
                await _productoRepository
                    .RegistrarProductoAsync(producto);

            if (resultado > 0)
            {
                TempData["Mensaje"] =
                    "Producto registrado correctamente.";

                return RedirectToAction(nameof(Index));
            }

            // Si la BD no guardó el producto,
            // eliminamos la imagen que acabamos de subir.
            if (!string.IsNullOrWhiteSpace(rutaImagen))
            {
                EliminarImagenFisica(rutaImagen);
            }

            ModelState.AddModelError(
                string.Empty,
                "No se pudo registrar el producto."
            );

            await CargarCombosCreateAsync(viewModel);

            return View(viewModel);
        }

      
        // DETALLE
      

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var producto =
                await _productoRepository
                    .ObtenerProductoPorIdAsync(id);

            if (producto == null)
            {
                return NotFound();
            }

            return View(producto);
        }


        // EDITAR PRODUCTO - GET

        [Authorize(Roles = "ADMIN")]
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var viewModel =
                await _productoRepository
                    .ObtenerProductoParaEditarAsync(id);

            if (viewModel == null)
            {
                return NotFound();
            }

            viewModel.Categorias =
                await _productoRepository
                    .ListarCategoriasAsync();

            viewModel.Marcas =
                await _productoRepository
                    .ListarMarcasAsync();

            return View(viewModel);
        }


        // EDITAR PRODUCTO - POST

        [Authorize(Roles = "ADMIN")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        [RequestSizeLimit(52428800)]
        [RequestFormLimits(MultipartBodyLengthLimit = 52428800)]
        public async Task<IActionResult> Edit(
            ProductoEditViewModel viewModel)
        {
            ValidarImagen(
                viewModel.NuevaImagen,
                "NuevaImagen"
            );

            if (!ModelState.IsValid)
            {
                await CargarCombosEditAsync(viewModel);

                return View(viewModel);
            }

            string? imagenAnterior =
                viewModel.ImagenActual;

            string? rutaImagen =
                viewModel.ImagenActual;

            string? nuevaImagenGuardada = null;

            if (viewModel.NuevaImagen != null)
            {
                nuevaImagenGuardada =
                    await GuardarImagenAsync(
                        viewModel.NuevaImagen
                    );

                rutaImagen = nuevaImagenGuardada;
            }

            Producto producto = new()
            {
                IdProducto = viewModel.IdProducto,
                Nombre = viewModel.Nombre,
                Descripcion = viewModel.Descripcion,
                Precio = viewModel.Precio,
                Stock = viewModel.Stock,
                StockMinimo = viewModel.StockMinimo,
                FechaVencimiento = viewModel.FechaVencimiento,
                Estado = viewModel.Estado,
                IdCategoria = viewModel.IdCategoria,
                IdMarca = viewModel.IdMarca,
                Imagen = rutaImagen
            };

            bool resultado =
                await _productoRepository
                    .ActualizarProductoAsync(producto);

            if (resultado)
            {
                // Solo eliminamos la imagen anterior
                // cuando la BD se actualizó correctamente.
                if (viewModel.NuevaImagen != null &&
                    !string.IsNullOrWhiteSpace(imagenAnterior))
                {
                    EliminarImagenFisica(imagenAnterior);
                }

                TempData["Mensaje"] =
                    "Producto actualizado correctamente.";

                return RedirectToAction(nameof(Index));
            }

            // Si falló SQL, borramos la nueva imagen,
            // porque no quedó asociada al producto.
            if (!string.IsNullOrWhiteSpace(nuevaImagenGuardada))
            {
                EliminarImagenFisica(
                    nuevaImagenGuardada
                );
            }

            ModelState.AddModelError(
                string.Empty,
                "No se pudo actualizar el producto."
            );

            await CargarCombosEditAsync(viewModel);

            return View(viewModel);
        }


        // ELIMINACIÓN LÓGICA - GET

        [Authorize(Roles = "ADMIN")]
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var producto =
                await _productoRepository
                    .ObtenerProductoPorIdAsync(id);

            if (producto == null)
            {
                return NotFound();
            }

            return View(producto);
        }


        // ELIMINACIÓN LÓGICA - POST

        [Authorize(Roles = "ADMIN")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(
            int id)
        {
            int resultado =
                await _productoRepository
                    .EliminarProductoLogicoAsync(id);

            if (resultado > 0)
            {
                TempData["Mensaje"] =
                    "Producto desactivado correctamente.";
            }
            else
            {
                TempData["Error"] =
                    "El producto no existe o ya se encuentra inactivo.";
            }

            return RedirectToAction(nameof(Index));
        }


        // REACTIVAR PRODUCTO

        [Authorize(Roles = "ADMIN")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Reactivate(int id)
        {
            int resultado =
                await _productoRepository
                    .ReactivarProductoAsync(id);

            if (resultado > 0)
            {
                TempData["Mensaje"] =
                    "Producto reactivado correctamente.";
            }
            else
            {
                TempData["Error"] =
                    "El producto no existe o ya se encuentra activo.";
            }

            return RedirectToAction(nameof(Index));
        }

       
        // CARGAR COMBOS - CREATE
       
        private async Task CargarCombosCreateAsync(
            ProductoCreateViewModel viewModel)
        {
            viewModel.Categorias =
                await _productoRepository
                    .ListarCategoriasAsync();

            viewModel.Marcas =
                await _productoRepository
                    .ListarMarcasAsync();
        }

      
        // CARGAR COMBOS - EDIT
 

        private async Task CargarCombosEditAsync(
            ProductoEditViewModel viewModel)
        {
            viewModel.Categorias =
                await _productoRepository
                    .ListarCategoriasAsync();

            viewModel.Marcas =
                await _productoRepository
                    .ListarMarcasAsync();
        }

       
        // VALIDAR IMAGEN


        private void ValidarImagen(
            IFormFile? imagen,
            string propiedad)
        {
            if (imagen == null)
            {
                return;
            }

            string extension =
                Path.GetExtension(imagen.FileName)
                    .ToLower();

            string[] extensionesPermitidas =
            {
                ".jpg",
                ".jpeg",
                ".png",
                ".webp",
                ".gif"
            };

            if (!extensionesPermitidas.Contains(extension))
            {
                ModelState.AddModelError(
                    propiedad,
                    "Solo se permiten imágenes JPG, JPEG, PNG o WEBP."
                );
            }

            if (imagen.Length > MaximoImagenBytes)
            {
                ModelState.AddModelError(
                    propiedad,
                    "La imagen no puede superar los 90 KB."
                );
            }
        }

     
        // GUARDAR IMAGEN

        private async Task<string> GuardarImagenAsync(
            IFormFile imagen)
        {
            string extension =
                Path.GetExtension(imagen.FileName)
                    .ToLower();

            string nombreArchivo =
                Guid.NewGuid().ToString() + extension;

            string carpetaImagenes =
                Path.Combine(
                    _environment.WebRootPath,
                    "images",
                    "productos"
                );

            if (!Directory.Exists(carpetaImagenes))
            {
                Directory.CreateDirectory(
                    carpetaImagenes
                );
            }

            string rutaFisica =
                Path.Combine(
                    carpetaImagenes,
                    nombreArchivo
                );

            await using FileStream stream =
                new FileStream(
                    rutaFisica,
                    FileMode.Create
                );

            await imagen.CopyToAsync(stream);

            return "/images/productos/"
                   + nombreArchivo;
        }

     
        // ELIMINAR IMAGEN FÍSICA
    

        private void EliminarImagenFisica(
            string rutaImagen)
        {
            string rutaRelativa =
                rutaImagen
                    .TrimStart('/')
                    .Replace(
                        '/',
                        Path.DirectorySeparatorChar
                    );

            string rutaFisica =
                Path.Combine(
                    _environment.WebRootPath,
                    rutaRelativa
                );

            if (System.IO.File.Exists(rutaFisica))
            {
                System.IO.File.Delete(rutaFisica);
            }
        }
    }
}
