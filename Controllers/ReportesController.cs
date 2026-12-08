using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ComercialNazareth.Data.Interfaces;
using ComercialNazareth.ViewModels;
using ClosedXML.Excel;

namespace ComercialNazareth.Controllers
{
    [Authorize(Roles = "ADMIN")]
    public class ReportesController : Controller
    {
        private readonly IReporteRepository _reporteRepository;

        public ReportesController(
            IReporteRepository reporteRepository)
        {
            _reporteRepository = reporteRepository;
        }


        // =====================================================
        // INDEX
        // =====================================================

        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }


        // =====================================================
        // REPORTE DE VENTAS
        // =====================================================

        [HttpGet]
        public async Task<IActionResult> Ventas(
            DateTime? desde,
            DateTime? hasta,
            int pagina = 1)
        {
            const int pageSize = 10;


            // =========================================
            // VALIDAR PÁGINA
            // =========================================

            if (pagina < 1)
            {
                pagina = 1;
            }


            // =========================================
            // MODELO VACÍO
            // =========================================

            ReporteVentasIndexViewModel modelo =
                new ReporteVentasIndexViewModel
                {
                    PaginaActual = pagina,
                    PageSize = pageSize,
                    Desde = desde,
                    Hasta = hasta
                };


            // =========================================
            // VALIDAR FECHAS
            // =========================================

            if (!desde.HasValue || !hasta.HasValue)
            {
                return View(modelo);
            }


            if (desde > hasta)
            {
                TempData["Error"] =
                    "La fecha inicial no puede ser mayor que la fecha final.";

                return View(modelo);
            }


            // =========================================
            // OBTENER VENTAS
            // =========================================

            modelo =
                await _reporteRepository
                    .ObtenerVentasPorFechaAsync(
                        desde.Value,
                        hasta.Value,
                        pagina,
                        pageSize
                    );


            return View(modelo);
        }

        [HttpGet]
        public async Task<IActionResult> Productos()
        {
            var productos =
                await _reporteRepository
                    .ObtenerProductosMasVendidosAsync();

            return View(productos);
        }

        [HttpGet]
        public async Task<IActionResult> MetodoPago()
        {
            var resultados =
                await _reporteRepository
                    .ObtenerVentasPorMetodoPagoAsync();

            return View(resultados);
        }

        [HttpGet]
        public async Task<IActionResult> ExportarVentasExcel(
    DateTime? desde,
    DateTime? hasta)
        {
            // =========================================
            // VALIDAR FECHAS
            // =========================================

            if (!desde.HasValue || !hasta.HasValue)
            {
                TempData["Error"] =
                    "Debe seleccionar un rango de fechas.";

                return RedirectToAction(nameof(Ventas));
            }

            if (desde.Value > hasta.Value)
            {
                TempData["Error"] =
                    "La fecha inicial no puede ser mayor que la fecha final.";

                return RedirectToAction(
                    nameof(Ventas),
                    new
                    {
                        desde = desde.Value.ToString("yyyy-MM-dd"),
                        hasta = hasta.Value.ToString("yyyy-MM-dd")
                    }
                );
            }


            // =========================================
            // OBTENER TODAS LAS VENTAS
            // =========================================

            var ventas =
                await _reporteRepository
                    .ObtenerTodasLasVentasPorFechaAsync(
                        desde.Value,
                        hasta.Value
                    );


            // =========================================
            // CREAR LIBRO DE EXCEL
            // =========================================

            using var workbook =
                new XLWorkbook();

            var worksheet =
                workbook.Worksheets.Add("Ventas");


            // =========================================
            // CONFIGURACIÓN GENERAL
            // =========================================

            worksheet.Style.Font.FontName =
                "Arial";

            worksheet.Style.Font.FontSize =
                10;


            // =========================================
            // TÍTULO
            // =========================================

            worksheet.Cell("A1").Value =
                "COMERCIAL NAZARETH";

            worksheet.Range("A1:G1")
                .Merge();

            worksheet.Cell("A1")
                .Style.Font.Bold = true;

            worksheet.Cell("A1")
                .Style.Font.FontSize = 18;

            worksheet.Cell("A1")
                .Style.Font.FontColor =
                    XLColor.White;

            worksheet.Cell("A1")
                .Style.Fill.BackgroundColor =
                    XLColor.FromHtml("#0d6efd");

            worksheet.Cell("A1")
                .Style.Alignment.Horizontal =
                    XLAlignmentHorizontalValues.Center;

            worksheet.Cell("A1")
                .Style.Alignment.Vertical =
                    XLAlignmentVerticalValues.Center;

            worksheet.Row(1)
                .Height = 30;


            // =========================================
            // INFORMACIÓN DEL REPORTE
            // =========================================

            worksheet.Cell("A2").Value =
                "REPORTE DE VENTAS";

            worksheet.Range("A2:G2")
                .Merge();

            worksheet.Cell("A2")
                .Style.Font.Bold = true;

            worksheet.Cell("A2")
                .Style.Font.FontSize = 14;

            worksheet.Cell("A2")
                .Style.Alignment.Horizontal =
                    XLAlignmentHorizontalValues.Center;


            worksheet.Cell("A4").Value =
                "Desde:";

            worksheet.Cell("B4").Value =
                desde.Value;

            worksheet.Cell("B4")
                .Style.DateFormat.Format =
                    "dd/MM/yyyy";


            worksheet.Cell("D4").Value =
                "Hasta:";

            worksheet.Cell("E4").Value =
                hasta.Value;

            worksheet.Cell("E4")
                .Style.DateFormat.Format =
                    "dd/MM/yyyy";


            worksheet.Cell("A5").Value =
                "Total de ventas:";

            worksheet.Cell("B5").Value =
                ventas.Count;


            worksheet.Cell("D5").Value =
                "Total vendido:";

            worksheet.Cell("E5").Value =
                ventas.Sum(x => x.Total);

            worksheet.Cell("E5")
                .Style.NumberFormat.Format =
                    "\"S/ \"#,##0.00";


            // =========================================
            // ENCABEZADOS
            // =========================================

            int filaInicio =
                7;

            worksheet.Cell(filaInicio, 1).Value =
                "Venta";

            worksheet.Cell(filaInicio, 2).Value =
                "Fecha";

            worksheet.Cell(filaInicio, 3).Value =
                "Cliente";

            worksheet.Cell(filaInicio, 4).Value =
                "Usuario";

            worksheet.Cell(filaInicio, 5).Value =
                "Método de pago";

            worksheet.Cell(filaInicio, 6).Value =
                "Estado";

            worksheet.Cell(filaInicio, 7).Value =
                "Total";


            var encabezados =
                worksheet.Range(
                    filaInicio,
                    1,
                    filaInicio,
                    7
                );

            encabezados.Style.Font.Bold =
                true;

            encabezados.Style.Font.FontColor =
                XLColor.White;

            encabezados.Style.Fill.BackgroundColor =
                XLColor.FromHtml("#212529");

            encabezados.Style.Alignment.Horizontal =
                XLAlignmentHorizontalValues.Center;

            encabezados.Style.Alignment.Vertical =
                XLAlignmentVerticalValues.Center;


            // =========================================
            // DATOS
            // =========================================

            int fila =
                filaInicio + 1;

            foreach (var venta in ventas)
            {
                worksheet.Cell(fila, 1).Value =
                    venta.IdVenta;

                worksheet.Cell(fila, 2).Value =
                    venta.FechaVenta;

                worksheet.Cell(fila, 2)
                    .Style.DateFormat.Format =
                        "dd/MM/yyyy HH:mm";

                worksheet.Cell(fila, 3).Value =
                    venta.Cliente;

                worksheet.Cell(fila, 4).Value =
                    venta.Usuario;

                worksheet.Cell(fila, 5).Value =
                    venta.MetodoPago;

                worksheet.Cell(fila, 6).Value =
                    venta.Estado;

                worksheet.Cell(fila, 7).Value =
                    venta.Total;

                worksheet.Cell(fila, 7)
                    .Style.NumberFormat.Format =
                        "\"S/ \"#,##0.00";

                fila++;
            }


            // =========================================
            // TOTAL
            // =========================================

            if (ventas.Any())
            {
                worksheet.Cell(fila, 6).Value =
                    "TOTAL:";

                worksheet.Cell(fila, 7).FormulaA1 =
                    $"SUM(G{filaInicio + 1}:G{fila - 1})";

                worksheet.Cell(fila, 6)
                    .Style.Font.Bold = true;

                worksheet.Cell(fila, 7)
                    .Style.Font.Bold = true;

                worksheet.Cell(fila, 7)
                    .Style.NumberFormat.Format =
                        "\"S/ \"#,##0.00";

                worksheet.Range(
                    fila,
                    6,
                    fila,
                    7
                ).Style.Fill.BackgroundColor =
                    XLColor.FromHtml("#e9ecef");
            }


            // =========================================
            // FORMATO DE LA TABLA
            // =========================================

            int ultimaFila =
                ventas.Any()
                    ? fila
                    : filaInicio;

            var rango =
                worksheet.Range(
                    filaInicio,
                    1,
                    ultimaFila,
                    7
                );

            rango.Style.Border.OutsideBorder =
                XLBorderStyleValues.Thin;

            rango.Style.Border.InsideBorder =
                XLBorderStyleValues.Thin;

            rango.Style.Border.OutsideBorderColor =
                XLColor.LightGray;

            rango.Style.Border.InsideBorderColor =
                XLColor.LightGray;


            // =========================================
            // ALINEACIONES
            // =========================================

            worksheet.Column(1)
                .Style.Alignment.Horizontal =
                    XLAlignmentHorizontalValues.Center;

            worksheet.Column(2)
                .Style.Alignment.Horizontal =
                    XLAlignmentHorizontalValues.Center;

            worksheet.Column(5)
                .Style.Alignment.Horizontal =
                    XLAlignmentHorizontalValues.Center;

            worksheet.Column(6)
                .Style.Alignment.Horizontal =
                    XLAlignmentHorizontalValues.Center;

            worksheet.Column(7)
                .Style.Alignment.Horizontal =
                    XLAlignmentHorizontalValues.Right;


            // =========================================
            // ANCHO DE COLUMNAS
            // =========================================

            worksheet.Column(1).Width = 12;
            worksheet.Column(2).Width = 20;
            worksheet.Column(3).Width = 30;
            worksheet.Column(4).Width = 30;
            worksheet.Column(5).Width = 20;
            worksheet.Column(6).Width = 18;
            worksheet.Column(7).Width = 18;


            // =========================================
            // CONGELAR ENCABEZADOS
            // =========================================

            worksheet.SheetView.FreezeRows(
                filaInicio
            );


            // =========================================
            // FILTROS
            // =========================================

            if (ventas.Any())
            {
                worksheet.Range(
                    filaInicio,
                    1,
                    fila - 1,
                    7
                ).SetAutoFilter();
            }


            // =========================================
            // GENERAR ARCHIVO
            // =========================================

            using var stream =
                new MemoryStream();

            workbook.SaveAs(stream);

            stream.Position = 0;


            string nombreArchivo =
                $"Reporte_Ventas_{desde.Value:yyyyMMdd}_{hasta.Value:yyyyMMdd}.xlsx";


            return File(
                stream.ToArray(),
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                nombreArchivo
            );
        }

    }
}