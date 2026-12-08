using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ComercialNazareth.Data.Interfaces;
using ComercialNazareth.Services;
using ComercialNazareth.ViewModels;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using System.Security.Claims;

namespace ComercialNazareth.Controllers
{
    [Authorize(Roles = "ADMIN,VENDEDOR")]
    public class VentasController : Controller
    {
        private readonly IClienteRepository _clienteRepository;
        private readonly IVentaRepository _ventaRepository;

        public VentasController(IClienteRepository clienteRepository, IVentaRepository ventaRepository)
        {
            _clienteRepository = clienteRepository;
            _ventaRepository = ventaRepository;
        }

        // =====================================================
        // LISTAR VENTAS
        // =====================================================

        [HttpGet]
        public async Task<IActionResult> Index(
            string? busqueda,
            int pagina = 1)
        {
            const int cantidadPorPagina = 10;

            if (pagina < 1)
            {
                pagina = 1;
            }

            int totalRegistros =
                await _ventaRepository
                    .ContarVentasAsync(busqueda);

            int totalPaginas =
                (int)Math.Ceiling(
                    totalRegistros /
                    (double)cantidadPorPagina
                );

            if (totalPaginas > 0 &&
                pagina > totalPaginas)
            {
                pagina = totalPaginas;
            }

            var ventas =
                await _ventaRepository
                    .ListarVentasAsync(
                        busqueda,
                        pagina,
                        cantidadPorPagina
                    );

            VentaIndexViewModel viewModel = new()
            {
                Ventas = ventas,
                Busqueda = busqueda,
                PaginaActual = pagina,
                TotalPaginas = totalPaginas,
                TotalRegistros = totalRegistros
            };

            return View(viewModel);
        }

        // =====================================================
        // NUEVA VENTA - GET
        // =====================================================

        [HttpGet]
        public IActionResult Create()
        {
            VentaCreateViewModel viewModel = new()
            {
                MetodoPago = "EFECTIVO"
            };

            return View(viewModel);
        }

        // =====================================================
        // NUEVA VENTA - POST
        // =====================================================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            VentaCreateViewModel viewModel)
        {
            if (viewModel.Detalles == null ||
                viewModel.Detalles.Count == 0)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Debe agregar al menos un producto a la venta."
                );
            }

            if (!ModelState.IsValid)
            {
                return View(viewModel);
            }

            // ---------------------------------------------
            // Obtener usuario autenticado
            // ---------------------------------------------

            string? idUsuarioClaim =
                User.FindFirstValue(
                    ClaimTypes.NameIdentifier
                );

            if (string.IsNullOrWhiteSpace(idUsuarioClaim) ||
                !int.TryParse(
                    idUsuarioClaim,
                    out int idUsuario
                ))
            {
                return Unauthorized();
            }

            try
            {
                int idVenta =
                    await _ventaRepository
                        .RegistrarVentaAsync(
                            viewModel,
                            idUsuario
                        );

                TempData["Mensaje"] =
                    $"Venta #{idVenta} registrada correctamente.";

                return RedirectToAction(
                    nameof(Details),
                    new
                    {
                        id = idVenta
                    }
                );
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError(
                    string.Empty,
                    ex.Message
                );

                return View(viewModel);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(
                    string.Empty,
                    ex.ToString()
                );

                return View(viewModel);
            }
        }

        // =====================================================
        // DETALLE DE VENTA
        // =====================================================

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var venta =
                await _ventaRepository
                    .ObtenerVentaPorIdAsync(id);

            if (venta == null)
            {
                return NotFound();
            }

            return View(venta);
        }

        // =====================================================
        // BUSCAR CLIENTE POR DOCUMENTO
        // Se utilizará desde JavaScript en Create
        // =====================================================

        [HttpGet]
        public async Task<IActionResult> BuscarCliente(
            string numeroDocumento)
        {
            if (string.IsNullOrWhiteSpace(numeroDocumento))
            {
                return BadRequest(
                    new
                    {
                        encontrado = false,
                        mensaje =
                            "Ingrese un número de documento."
                    }
                );
            }

            var cliente =
                await _clienteRepository
                    .BuscarClientePorDocumentoAsync(
                        numeroDocumento
                    );

            if (cliente == null)
            {
                return Ok(
                    new
                    {
                        encontrado = false
                    }
                );
            }

            return Ok(
                new
                {
                    encontrado = true,

                    cliente = new
                    {
                        cliente.IdCliente,
                        cliente.TipoDocumento,
                        cliente.NumeroDocumento,
                        cliente.Nombres,
                        cliente.Apellidos,
                        cliente.Telefono,
                        cliente.Email
                    }
                }
            );
        }

        // =====================================================
        // GENERAR BOLETA
        // Se utilizará para descargar el detalle de la Venta
        // =====================================================

        [HttpGet]
        public async Task<IActionResult> Boleta(int id)
        {
            var venta =
                await _ventaRepository.ObtenerVentaPorIdAsync(id);

            if (venta == null)
            {
                return NotFound();
            }

            var document = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(21, 29.7f, Unit.Centimetre);

                    page.Margin(1.5f, Unit.Centimetre);

                    page.PageColor(Colors.White);

                    page.DefaultTextStyle(
                        x => x.FontSize(10)
                    );

                    // =========================================
                    // ENCABEZADO
                    // =========================================

                    page.Content()
                        .Column(column =>
                        {
                            column.Spacing(10);

                            // EMPRESA
                            column.Item()
                                .AlignCenter()
                                .Column(empresa =>
                                {
                                    empresa.Item()
                                        .Text("Comercial Nazareth")
                                        .Bold()
                                        .FontSize(20);

                                    empresa.Item()
                                        .Text("RUC: 20123456789")
                                        .FontSize(10);

                                    empresa.Item()
                                        .Text("Trujillo - La Libertad")
                                        .FontSize(9);
                                });


                            // TÍTULO
                            column.Item()
                                .Border(1)
                                .Padding(8)
                                .AlignCenter()
                                .Column(titulo =>
                                {
                                    titulo.Item()
                                        .Text("BOLETA DE VENTA")
                                        .Bold()
                                        .FontSize(14);

                                    titulo.Item()
                                        .Text($"N.° {venta.IdVenta}")
                                        .FontSize(11);
                                });


                            // DATOS DE LA VENTA
                            column.Item()
                                .Column(datos =>
                                {
                                    datos.Spacing(4);

                                    datos.Item()
                                        .Text(text =>
                                        {
                                            text.Span("Fecha: ")
                                                .Bold();

                                            text.Span(
                                                venta.FechaVenta
                                                    .ToString(
                                                        "dd/MM/yyyy HH:mm"
                                                    )
                                            );
                                        });

                                    datos.Item()
                                        .Text(text =>
                                        {
                                            text.Span("Cliente: ")
                                                .Bold();

                                            text.Span(
                                                venta.Cliente
                                            );
                                        });

                                    if (!string.IsNullOrWhiteSpace(
                                            venta.NumeroDocumento))
                                    {
                                        datos.Item()
                                            .Text(text =>
                                            {
                                                text.Span(
                                                    $"{venta.TipoDocumento}: "
                                                ).Bold();

                                                text.Span(
                                                    venta.NumeroDocumento
                                                );
                                            });
                                    }

                                    datos.Item()
                                        .Text(text =>
                                        {
                                            text.Span("Vendedor: ")
                                                .Bold();

                                            text.Span(
                                                venta.Usuario
                                            );
                                        });

                                    datos.Item()
                                        .Text(text =>
                                        {
                                            text.Span("Método de pago: ")
                                                .Bold();

                                            text.Span(
                                                venta.MetodoPago
                                            );
                                        });
                                });


                            // SEPARADOR
                            column.Item()
                                .LineHorizontal(1);


                            // PRODUCTOS
                            column.Item()
                                .Table(table =>
                                {
                                    table.ColumnsDefinition(columns =>
                                    {
                                        columns.RelativeColumn(3);

                                        columns.ConstantColumn(45);

                                        columns.ConstantColumn(75);

                                        columns.ConstantColumn(80);
                                    });


                                    // ENCABEZADO
                                    table.Header(header =>
                                    {
                                        header.Cell()
                                            .Text("Producto")
                                            .Bold();

                                        header.Cell()
                                            .AlignCenter()
                                            .Text("Cant.")
                                            .Bold();

                                        header.Cell()
                                            .AlignRight()
                                            .Text("P. Unit.")
                                            .Bold();

                                        header.Cell()
                                            .AlignRight()
                                            .Text("Importe")
                                            .Bold();
                                    });


                                    // DETALLES
                                    foreach (var item in venta.Detalles)
                                    {
                                        table.Cell()
                                            .PaddingVertical(5)
                                            .Text(
                                                item.Producto
                                            );

                                        table.Cell()
                                            .PaddingVertical(5)
                                            .AlignCenter()
                                            .Text(
                                                item.Cantidad.ToString()
                                            );

                                        table.Cell()
                                            .PaddingVertical(5)
                                            .AlignRight()
                                            .Text(
                                                $"S/ {item.PrecioUnitario:N2}"
                                            );

                                        table.Cell()
                                            .PaddingVertical(5)
                                            .AlignRight()
                                            .Text(
                                                $"S/ {item.Subtotal:N2}"
                                            );
                                    }
                                });


                            // SEPARADOR
                            column.Item()
                                .LineHorizontal(1);


                            // TOTAL
                            column.Item()
                                .AlignRight()
                                .Row(row =>
                                {
                                    row.AutoItem()
                                        .Text("TOTAL: ")
                                        .Bold()
                                        .FontSize(14);

                                    row.AutoItem()
                                        .Text(
                                            $"S/ {venta.Total:N2}"
                                        )
                                        .Bold()
                                        .FontSize(14)
                                        .FontColor(
                                            Colors.Green.Darken2
                                        );
                                });


                            // MENSAJE
                            column.Item()
                                .PaddingTop(15)
                                .AlignCenter()
                                .Column(mensaje =>
                                {
                                    mensaje.Item()
                                        .Text(
                                            "Gracias por su compra."
                                        )
                                        .Bold();

                                    mensaje.Item()
                                        .Text(
                                            "Documento de uso interno."
                                        )
                                        .FontSize(8)
                                        .FontColor(
                                            Colors.Grey.Darken1
                                        );

                                    mensaje.Item()
                                        .Text(
                                            "No válido como comprobante electrónico."
                                        )
                                        .FontSize(8)
                                        .FontColor(
                                            Colors.Grey.Darken1
                                        );
                                });
                        });


                    // =========================================
                    // PIE
                    // =========================================

                    page.Footer()
                        .AlignCenter()
                        .Text(text =>
                        {
                            text.Span("Comercial Nazareth - Uso interno");
                        });
                });
            });


            // =========================================
            // GENERAR PDF
            // =========================================

            byte[] pdf = document.GeneratePdf();


            // =========================================
            // DESCARGAR
            // =========================================

            return File(
                pdf,
                "application/pdf",
                $"ComercialNazareth_Boleta_{venta.IdVenta}.pdf"
            );
        }

        // =====================================================
        // BUSCAR PRODUCTOS
        // Se utilizará desde JavaScript en Create
        // =====================================================

        [HttpGet]
        public async Task<IActionResult> BuscarProductos(
            string? busqueda)
        {
            var productos =
                await _ventaRepository
                    .BuscarProductosAsync(busqueda);

            return Ok(productos);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RegistrarClienteRapido(ClienteCreateViewModel viewModel)
        {
            if (!ModelState.IsValid)
            {
                var errores =
                    ModelState
                        .Where(x => x.Value?.Errors.Count > 0)
                        .SelectMany(x =>
                            x.Value!.Errors.Select(e =>
                                e.ErrorMessage
                            )
                        )
                        .ToList();

                return BadRequest(
                    new
                    {
                        registrado = false,
                        errores
                    }
                );
            }

            try
            {
                int resultado =
                    await _clienteRepository
                        .RegistrarClienteAsync(viewModel);

                if (resultado <= 0)
                {
                    return BadRequest(
                        new
                        {
                            registrado = false,
                            errores = new[]
                            {
                        "No se pudo registrar el cliente."
                            }
                        }
                    );
                }

                var cliente =
                    await _clienteRepository
                        .BuscarClientePorDocumentoAsync(
                            viewModel.NumeroDocumento
                        );

                if (cliente == null)
                {
                    return BadRequest(
                        new
                        {
                            registrado = false,
                            errores = new[]
                            {
                        "El cliente fue registrado, pero no se pudo recuperar."
                            }
                        }
                    );
                }

                return Ok(
                    new
                    {
                        registrado = true,

                        cliente = new
                        {
                            cliente.IdCliente,
                            cliente.TipoDocumento,
                            cliente.NumeroDocumento,
                            cliente.Nombres,
                            cliente.Apellidos,
                            cliente.Telefono,
                            cliente.Email
                        }
                    }
                );
            }
            catch
            {
                return BadRequest(
                    new
                    {
                        registrado = false,
                        errores = new[]
                        {
                    "No se pudo registrar el cliente. Verifique que el documento no esté registrado."
                        }
                    }
                );
            }
        }
    }
}
