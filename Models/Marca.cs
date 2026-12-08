namespace ComercialNazareth.Models
{
    public class Marca
    {
        public int IdMarca { get; set; }

        public string Nombre { get; set; } = string.Empty;

        public bool Estado { get; set; }

        public DateTime FechaCreacion { get; set; }

        public DateTime? FechaActualizacion { get; set; }
    }
}