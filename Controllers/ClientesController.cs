using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ComercialNazareth.Data.Interfaces;
using ComercialNazareth.Services;
using ComercialNazareth.ViewModels;

namespace ComercialNazareth.Controllers
{
    [Authorize(Roles = "ADMIN,VENDEDOR")]
    public class ClientesController : Controller
    {
        private readonly IClienteRepository _clienteRepository;
        private readonly IReniecService _reniecService;

        public ClientesController(
            IClienteRepository clienteRepository,
            IReniecService reniecService)
        {
            _clienteRepository = clienteRepository;
            _reniecService = reniecService;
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
                await _clienteRepository.ContarClientesAsync(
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

            var clientes =
                await _clienteRepository.ListarClientesAsync(
                    busqueda,
                    estado,
                    pagina,
                    cantidadPorPagina
                );

            ClienteIndexViewModel viewModel = new()
            {
                Clientes = clientes,
                Busqueda = busqueda,
                Estado = estado,
                PaginaActual = pagina,
                TotalPaginas = totalPaginas,
                TotalRegistros = totalRegistros
            };

            return View(viewModel);
        }

        // BUSCAR POR DNI

        [HttpGet]
        public async Task<IActionResult> BuscarDni(string dni)
        {
            if (string.IsNullOrWhiteSpace(dni))
            {
                return BadRequest(new
                {
                    encontrado = false,
                    mensaje = "Ingrese un número de DNI."
                });
            }

            dni = dni.Trim();

            if (dni.Length != 8 ||
                !dni.All(char.IsDigit))
            {
                return BadRequest(new
                {
                    encontrado = false,
                    mensaje = "El DNI debe tener 8 dígitos."
                });
            }

            // =========================================
            // 1. BUSCAR EN BD LOCAL
            // =========================================

            var clienteLocal =
                await _clienteRepository
                    .BuscarClientePorDocumentoAsync(dni);

            if (clienteLocal != null)
            {
                return Ok(new
                {
                    encontrado = true,
                    registrado = true,

                    cliente = new
                    {
                        clienteLocal.IdCliente,
                        clienteLocal.NumeroDocumento,
                        clienteLocal.Nombres,
                        clienteLocal.Apellidos
                    }
                });
            }

            // =========================================
            // 2. CONSULTAR API RENIEC
            // =========================================

            PersonaReniecViewModel? persona;

            try
            {
                persona = await _reniecService
                    .BuscarPorDniAsync(dni);
            }
            catch (InvalidOperationException)
            {
                return StatusCode(StatusCodes.Status503ServiceUnavailable, new
                {
                    encontrado = false,
                    registrado = false,
                    mensaje =
                        "La consulta por DNI todavía no está configurada. " +
                        "Puede continuar registrando al cliente manualmente."
                });
            }
            catch (HttpRequestException)
            {
                return StatusCode(StatusCodes.Status503ServiceUnavailable, new
                {
                    encontrado = false,
                    registrado = false,
                    mensaje =
                        "APIsPerú no está disponible en este momento. " +
                        "Puede continuar registrando al cliente manualmente."
                });
            }
            catch (TaskCanceledException)
            {
                return StatusCode(StatusCodes.Status504GatewayTimeout, new
                {
                    encontrado = false,
                    registrado = false,
                    mensaje =
                        "La consulta por DNI tardó demasiado. " +
                        "Puede continuar registrando al cliente manualmente."
                });
            }
            catch (System.Text.Json.JsonException)
            {
                return StatusCode(StatusCodes.Status502BadGateway, new
                {
                    encontrado = false,
                    registrado = false,
                    mensaje =
                        "APIsPerú devolvió una respuesta que no se pudo leer. " +
                        "Puede continuar registrando al cliente manualmente."
                });
            }

            if (persona == null)
            {
                return Ok(new
                {
                    encontrado = false,
                    registrado = false,
                    mensaje =
                        "No se encontraron datos para el DNI ingresado."
                });
            }

            return Ok(new
            {
                encontrado = true,
                registrado = false,

                persona = new
                {
                    dni = persona.Dni,
                    nombres = persona.Nombres,
                    apellidoPaterno = persona.ApellidoPaterno,
                    apellidoMaterno = persona.ApellidoMaterno
                }
            });
        }


        // CREATE - GET


        [HttpGet]
        public IActionResult Create()
        {
            return View(
                new ClienteCreateViewModel
                {
                    TipoDocumento = "DNI"
                }
            );
        }

       
        // CREATE - POST
       
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            ClienteCreateViewModel viewModel)
        {
            if (!ModelState.IsValid)
            {
                return View(viewModel);
            }

            int resultado =
                await _clienteRepository
                    .RegistrarClienteAsync(viewModel);

            if (resultado > 0)
            {
                TempData["Mensaje"] =
                    "Cliente registrado correctamente.";

                return RedirectToAction(nameof(Index));
            }

            ModelState.AddModelError(
                string.Empty,
                "No se pudo registrar el cliente."
            );

            return View(viewModel);
        }

       
        // DETAILS
       

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var cliente =
                await _clienteRepository
                    .ObtenerClientePorIdAsync(id);

            if (cliente == null)
            {
                return NotFound();
            }

            return View(cliente);
        }

       
        // EDIT - GET
        

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var cliente =
                await _clienteRepository
                    .ObtenerClienteParaEditarAsync(id);

            if (cliente == null)
            {
                return NotFound();
            }

            return View(cliente);
        }

       
        // EDIT - POST
       

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            ClienteEditViewModel viewModel)
        {
            if (!ModelState.IsValid)
            {
                return View(viewModel);
            }

            bool resultado =
                await _clienteRepository
                    .ActualizarClienteAsync(viewModel);

            if (resultado)
            {
                TempData["Mensaje"] =
                    "Cliente actualizado correctamente.";

                return RedirectToAction(nameof(Index));
            }

            ModelState.AddModelError(
                string.Empty,
                "No se pudo actualizar el cliente."
            );

            return View(viewModel);
        }

       
        // DELETE - GET

        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var cliente =
                await _clienteRepository
                    .ObtenerClientePorIdAsync(id);

            if (cliente == null)
            {
                return NotFound();
            }

            return View(cliente);
        }

       
        // DELETE LÓGICO - POST
      

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(
            int id)
        {
            int resultado =
                await _clienteRepository
                    .EliminarClienteLogicoAsync(id);

            if (resultado > 0)
            {
                TempData["Mensaje"] =
                    "Cliente desactivado correctamente.";
            }
            else
            {
                TempData["Error"] =
                    "El cliente no existe o ya se encuentra inactivo.";
            }

            return RedirectToAction(nameof(Index));
        }

       
        // REACTIVAR
      

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Reactivate(int id)
        {
            int resultado =
                await _clienteRepository
                    .ReactivarClienteAsync(id);

            if (resultado > 0)
            {
                TempData["Mensaje"] =
                    "Cliente reactivado correctamente.";
            }
            else
            {
                TempData["Error"] =
                    "El cliente no existe o ya se encuentra activo.";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
