using System.ComponentModel.DataAnnotations;
using ComercialNazareth.Models;

namespace ComercialNazareth.ViewModels
{
    public class ProductoEditViewModel
    {
        public int IdProducto { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio.")]
        [StringLength(150)]
        public string Nombre { get; set; } = string.Empty;

        [StringLength(300)]
        public string? Descripcion { get; set; }

        [Required(ErrorMessage = "El precio es obligatorio.")]
        [Range(0.01, 999999, ErrorMessage = "El precio debe ser mayor que cero.")]
        public decimal Precio { get; set; }

        [Required(ErrorMessage = "El stock es obligatorio.")]
        [Range(0, int.MaxValue, ErrorMessage = "El stock no puede ser negativo.")]
        public int Stock { get; set; }

        [Required(ErrorMessage = "El stock mínimo es obligatorio.")]
        [Range(0, int.MaxValue,
    ErrorMessage = "El stock mínimo no puede ser negativo.")]
        public int StockMinimo { get; set; }

        [DataType(DataType.Date)]
        public DateTime? FechaVencimiento { get; set; }

        [Required(ErrorMessage = "Seleccione una categoría.")]
        public int IdCategoria { get; set; }

        [Required(ErrorMessage = "Seleccione una marca.")]
        public int IdMarca { get; set; }

        public bool Estado { get; set; }
        public string? ImagenActual { get; set; }

        public IFormFile? NuevaImagen { get; set; }

        public List<Categoria> Categorias { get; set; } = new();

        public List<Marca> Marcas { get; set; } = new();
    }
}
