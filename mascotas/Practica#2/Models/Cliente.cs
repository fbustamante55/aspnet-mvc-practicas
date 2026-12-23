using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Practica_2.Models
{
    [Table("Clientes")]
    public class Cliente
    {
        [Key]
        public long IdCliente { get; set; }

        [Required(ErrorMessage = "La cédula es obligatoria.")]
        [StringLength(50, ErrorMessage = "La cédula no puede superar 50 caracteres.")]
        [Display(Name = "Cédula")]
        public string Cedula { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio.")]
        [StringLength(100, ErrorMessage = "El nombre no puede superar 100 caracteres.")]
        public string Nombre { get; set; }

        [Required(ErrorMessage = "El correo electrónico es obligatorio.")]
        [EmailAddress(ErrorMessage = "El correo electrónico no es válido.")]
        [StringLength(100, ErrorMessage = "El correo no puede superar 100 caracteres.")]
        [Display(Name = "Correo Electrónico")]
        public string Correo { get; set; }

        public bool Estado { get; set; }

        public virtual ICollection<Mascota> Mascotas { get; set; }
    }
}
