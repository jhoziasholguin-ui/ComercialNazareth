using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using ComercialNazareth.API.DTOs;
using ComercialNazareth.API.Hubs;
using ComercialNazareth.API.Services;

namespace ComercialNazareth.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class VentasController : ControllerBase
    {
        private readonly IVentaService _ventaService;
        private readonly IHubContext<DashboardHub> _hubContext;

        public VentasController(
            IVentaService ventaService,
            IHubContext<DashboardHub> hubContext)
        {
            _ventaService = ventaService;
            _hubContext = hubContext;
        }


        // =====================================================
        // LISTAR VENTAS
        // GET: api/ventas
        // =====================================================

        [HttpGet]
        public async Task<IActionResult> ListarVentas(
            [FromQuery] string? busqueda,
            [FromQuery] int pagina = 1,
            [FromQuery] int cantidadPorPagina = 10)
        {
            try
            {
                var ventas =
                    await _ventaService.ListarVentasAsync(
                        busqueda,
                        pagina,
                        cantidadPorPagina
                    );

                return Ok(ventas);
            }
            catch (Exception)
            {
                return StatusCode(
                    500,
                    new
                    {
                        mensaje =
                            "Ocurrió un error al obtener las ventas."
                    }
                );
            }
        }


        // =====================================================
        // CONTAR VENTAS
        // GET: api/ventas/contar
        // =====================================================

        [HttpGet("contar")]
        public async Task<IActionResult> ContarVentas(
            [FromQuery] string? busqueda)
        {
            try
            {
                int cantidad =
                    await _ventaService.ContarVentasAsync(
                        busqueda
                    );

                return Ok(
                    new
                    {
                        total = cantidad
                    }
                );
            }
            catch (Exception)
            {
                return StatusCode(
                    500,
                    new
                    {
                        mensaje =
                            "Ocurrió un error al contar las ventas."
                    }
                );
            }
        }


        // =====================================================
        // BUSCAR PRODUCTOS
        // GET: api/ventas/productos
        // =====================================================

        [HttpGet("productos")]
        public async Task<IActionResult> BuscarProductos(
            [FromQuery] string? busqueda)
        {
            try
            {
                var productos =
                    await _ventaService
                        .BuscarProductosAsync(
                            busqueda
                        );

                return Ok(productos);
            }
            catch (Exception)
            {
                return StatusCode(
                    500,
                    new
                    {
                        mensaje =
                            "Ocurrió un error al buscar los productos."
                    }
                );
            }
        }


        // =====================================================
        // OBTENER VENTA POR ID
        // GET: api/ventas/5
        // =====================================================

        [HttpGet("{id:int}")]
        public async Task<IActionResult> ObtenerVenta(
            int id)
        {
            try
            {
                var venta =
                    await _ventaService
                        .ObtenerVentaPorIdAsync(id);

                if (venta == null)
                {
                    return NotFound(
                        new
                        {
                            mensaje =
                                "La venta no existe."
                        }
                    );
                }

                return Ok(venta);
            }
            catch (Exception)
            {
                return StatusCode(
                    500,
                    new
                    {
                        mensaje =
                            "Ocurrió un error al obtener la venta."
                    }
                );
            }
        }


        // =====================================================
        // REGISTRAR VENTA
        // POST: api/ventas
        // =====================================================

        [HttpPost]
        public async Task<IActionResult> RegistrarVenta(
            [FromBody] VentaCreateDto dto)
        {
            try
            {
                if (dto.Detalles == null ||
                    dto.Detalles.Count == 0)
                {
                    return BadRequest(
                        new
                        {
                            mensaje =
                                "La venta debe contener al menos un producto."
                        }
                    );
                }

                if (!Request.Headers.TryGetValue(
                        "X-IdUsuario",
                        out var idUsuarioHeader))
                {
                    return BadRequest(
                        new
                        {
                            mensaje =
                                "No se especificó el usuario."
                        }
                    );
                }

                if (!int.TryParse(
                        idUsuarioHeader,
                        out int idUsuario))
                {
                    return BadRequest(
                        new
                        {
                            mensaje =
                                "El IdUsuario no es válido."
                        }
                    );
                }

                int idVenta =
                    await _ventaService
                        .RegistrarVentaAsync(
                            dto,
                            idUsuario
                        );

                await _hubContext.Clients.All
                        .SendAsync(
                            "VentaRegistrada",
                            new
                            {
                                idVenta = idVenta
                            }
                        );

                return Ok(
                    new
                    {
                        idVenta = idVenta,

                        mensaje =
                            "Venta registrada correctamente."
                    }
                );
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(
                    new
                    {
                        mensaje = ex.Message
                    }
                );
            }
            catch (Exception)
            {
                return StatusCode(
                    500,
                    new
                    {
                        mensaje =
                            "Ocurrió un error al registrar la venta."
                    }
                );
            }
        }
    }
}