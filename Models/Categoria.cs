using System.ComponentModel.DataAnnotations;

namespace BlazorBienesRaices.Models
{
    public class Categoria
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string NombreCategoria { get; set; }
        [Required]
        public string Descripcion{ get; set; }
        [Required]
        public DateTime FechaCreacion {  get; set; } = DateTime.Now;
        public DateTime FechaActualizacion {  get; set; }

        public virtual ICollection<Propiedad> Propiedads { get; set; }
    }
}
