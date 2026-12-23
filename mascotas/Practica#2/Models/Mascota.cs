using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Practica_2.Models
{
    [Table("Mascotas")]
    public class Mascota
    {
        [Key]
        public long IdMascota { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio.")]
        [StringLength(100, ErrorMessage = "El nombre no puede superar 100 caracteres.")]
        public string Nombre { get; set; }

        [Required(ErrorMessage = "La especie es obligatoria.")]
        [StringLength(100, ErrorMessage = "La especie no puede superar 100 caracteres.")]
        public string Especie { get; set; }

        [Required(ErrorMessage = "La raza es obligatoria.")]
        [StringLength(100, ErrorMessage = "La raza no puede superar 100 caracteres.")]
        public string Raza { get; set; }

        [Required(ErrorMessage = "El peso es obligatorio.")]
        [Range(typeof(decimal), "0.01", "999999.99", ErrorMessage = "El peso debe ser mayor a 0.")]
        public decimal Peso { get; set; }

        [Required(ErrorMessage = "El cliente es obligatorio.")]
        [Display(Name = "Cliente")]
        public long IdCliente { get; set; }

        [ForeignKey("IdCliente")]
        public virtual Cliente Cliente { get; set; }
    }
}
