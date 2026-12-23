using System.ComponentModel.DataAnnotations;

namespace casodestudio.Models
{
    public class Reserva
    {
        [Display(Name = "Número de habitación")]
        [Required(ErrorMessage = "El número de habitación es obligatorio.")]
        [StringLength(10, ErrorMessage = "El número de habitación no puede tener más de 10 caracteres.")]
        public string NumeroHabitacion { get; set; }

        [Display(Name = "Monto total")]
        [Required(ErrorMessage = "El monto total es obligatorio.")]
        [Range(typeof(decimal), "0.01", "99999999.99", ErrorMessage = "El monto total debe ser un número mayor a 0 y menor a 100,000,000.")]
        public decimal? MontoTotal { get; set; }

        [Display(Name = "Tipo de habitación")]
        [Required(ErrorMessage = "Debe seleccionar un tipo de habitación.")]
        public int? TipoHabitacion { get; set; }
    }
}
