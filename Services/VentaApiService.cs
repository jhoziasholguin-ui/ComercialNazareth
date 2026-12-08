using System.Net.Http.Json;
using ComercialNazareth.ViewModels;

namespace ComercialNazareth.Services
{
    public class VentaApiService
    {
        private readonly HttpClient _httpClient;

        public VentaApiService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        // =====================================================
        // LISTAR VENTAS
        // =====================================================

        public async Task<List<VentaViewModel>> ListarVentasAsync(string? busqueda, int pagina, int cantidadPorPagina)
        {
            string url =
                $"api/ventas?busqueda={Uri.EscapeDataString(busqueda ?? "")}" +
                $"&pagina={pagina}" +
                $"&cantidadPorPagina={cantidadPorPagina}";

            var resultado =
                await _httpClient.GetFromJsonAsync<
                    List<VentaViewModel>
                >(url);

            return resultado ?? new List<VentaViewModel>();
        }


        // =====================================================
        // CONTAR VENTAS
        // =====================================================

        public async Task<int> ContarVentasAsync(string? busqueda)
        {
            string url =
                $"api/ventas/contar?busqueda=" +
                $"{Uri.EscapeDataString(busqueda ?? "")}";

            var resultado =
                await _httpClient.GetFromJsonAsync<
                    ContarVentasResponse
                >(url);

            return resultado?.Total ?? 0;
        }


        // =====================================================
        // BUSCAR PRODUCTOS
        // =====================================================

        public async Task<List<VentaProductoViewModel>>
            BuscarProductosAsync(string? busqueda)
        {
            string url =
                $"api/ventas/productos?busqueda=" +
                $"{Uri.EscapeDataString(busqueda ?? "")}";

            var resultado =
                await _httpClient.GetFromJsonAsync<
                    List<VentaProductoViewModel>
                >(url);

            return resultado ?? new List<VentaProductoViewModel>();
        }


        // =====================================================
        // OBTENER VENTA
        // =====================================================

        public async Task<VentaDetailsViewModel?>
            ObtenerVentaPorIdAsync(int id)
        {
            return await _httpClient
                .GetFromJsonAsync<VentaDetailsViewModel>(
                    $"api/ventas/{id}"
                );
        }


        // =====================================================
        // REGISTRAR VENTA
        // =====================================================

        public async Task<int> RegistrarVentaAsync(
            VentaCreateViewModel viewModel,
            int idUsuario)
        {
            var dto = new
            {
                idCliente = viewModel.IdCliente,
                metodoPago = viewModel.MetodoPago,

                detalles = viewModel.Detalles
                    .Select(d => new
                    {
                        idProducto = d.IdProducto,
                        cantidad = d.Cantidad
                    })
                    .ToList()
            };

            using var request =
                new HttpRequestMessage(
                    HttpMethod.Post,
                    "api/ventas"
                );

            request.Content =
                JsonContent.Create(dto);

            request.Headers.Add(
                "X-IdUsuario",
                idUsuario.ToString()
            );

            using HttpResponseMessage response =
                await _httpClient.SendAsync(request);

            if (!response.IsSuccessStatusCode)
            {
                string error =
                    await response.Content
                        .ReadAsStringAsync();

                throw new InvalidOperationException(error);
            }

            var resultado =
                await response.Content
                    .ReadFromJsonAsync<
                        RegistroVentaResponse
                    >();

            if (resultado == null)
            {
                throw new InvalidOperationException(
                    "El API no devolvió una respuesta válida."
                );
            }

            return resultado.IdVenta;
        }


        // =====================================================
        // RESPUESTAS DEL API
        // =====================================================

        private class ContarVentasResponse
        {
            public int Total { get; set; }
        }

        private class RegistroVentaResponse
        {
            public int IdVenta { get; set; }

            public string Mensaje { get; set; } =
                string.Empty;
        }
    }
}