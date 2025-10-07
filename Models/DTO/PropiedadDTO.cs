using System.ComponentModel.DataAnnotations;

namespace BlazorBienesRaices.Models.DTO
{
    public class PropiedadDTO
    {
        [Key]
        public int Id { get; set; }
        [Required(ErrorMessage = "El nombre es obligatorio")]
        [StringLength(30, MinimumLength = 5, ErrorMessage = "El nombre debe estar entre 5 y 30 carácteres")]
        public string Nombre { get; set; }
        [Required(ErrorMessage = "La descripción es obligatoria")]
        [StringLength(300, MinimumLength = 20, ErrorMessage = "La descripción debe estar entre 20 y 300 carácteres")]
        public string Descripcion { get; set; }
        [Required(ErrorMessage = "Debe ingresar un área")]
        [Range(1, 5000, ErrorMessage = "Ingrese un número válido para el área")]
        public int Area { get; set; }
        [Required(ErrorMessage = "Las habitaciones son obligatorias")]
        [Range(1, 10, ErrorMessage = "Ingrese un número válido para las habitaciones")]
        public int Habitaciones {  get; set; }
        [Required(ErrorMessage = "Los baños son obligatorios")]
        [Range(1, 5, ErrorMessage = "Ingrese un número válido para los baños")]
        public int Banios { get; set; }
        [Required(ErrorMessage = "El parqueadero es obligatorio")]
        [Range(1, 20, ErrorMessage = "Ingrese un número válido para el estacionamiento")]
        public int Parqueadero { get; set; }
        [Required(ErrorMessage = "El precio es obligatorio")]
        public double Precio { get; set; }
        [Required]
        public bool Activo { get; set; }

        public DateTime FechaCreacion { get; set; } = DateTime.Now;
        public DateTime FechaActualizacion { get; set; }
        public int CategoriaID { get; set; }

        public virtual ICollection<ImagenPropiedad> ImagenPropiedad { get; set; }
        public List<string> UrlImagenes {  get; set; }
    }
}
