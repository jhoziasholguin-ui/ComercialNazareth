using System.Text.Json.Serialization;

namespace ComercialNazareth.ViewModels
{
    public class PersonaReniecViewModel
    {
        [JsonPropertyName("dni")]
        public string Dni { get; set; } = string.Empty;

        [JsonPropertyName("nombres")]
        public string Nombres { get; set; } = string.Empty;

        [JsonPropertyName("apellidoPaterno")]
        public string ApellidoPaterno { get; set; } = string.Empty;

        [JsonPropertyName("apellidoMaterno")]
        public string ApellidoMaterno { get; set; } = string.Empty;

        [JsonPropertyName("codVerifica")]
        public int? CodigoVerificacion { get; set; }
    }
}
