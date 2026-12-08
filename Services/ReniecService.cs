using System.Net;
using System.Net.Http.Json;
using ComercialNazareth.ViewModels;

namespace ComercialNazareth.Services
{
    public class ReniecService : IReniecService
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;

        public ReniecService(
            HttpClient httpClient,
            IConfiguration configuration)
        {
            _httpClient = httpClient;
            _configuration = configuration;
        }

        public async Task<PersonaReniecViewModel?> BuscarPorDniAsync(
            string dni)
        {
            if (string.IsNullOrWhiteSpace(dni))
            {
                return null;
            }

            dni = dni.Trim();

            if (dni.Length != 8 ||
                !dni.All(char.IsDigit))
            {
                return null;
            }

            string? token =
                _configuration["ReniecApi:Token"];

            if (string.IsNullOrWhiteSpace(token) ||
                token == "CONFIGURAR_EN_SECRET_MANAGER")
            {
                throw new InvalidOperationException(
                    "La consulta por DNI requiere configurar el token de APIsPerú."
                );
            }

            string url =
                $"dni/{dni}?token={Uri.EscapeDataString(token)}";

            using HttpResponseMessage response =
                await _httpClient.GetAsync(url);

            if (response.StatusCode == HttpStatusCode.NotFound)
            {
                return null;
            }

            if (!response.IsSuccessStatusCode)
            {
                response.EnsureSuccessStatusCode();
            }

            var persona =
                await response.Content
                    .ReadFromJsonAsync<PersonaReniecViewModel>();

            if (persona == null ||
                string.IsNullOrWhiteSpace(persona.Dni))
            {
                return null;
            }

            return persona;
        }
    }
}
