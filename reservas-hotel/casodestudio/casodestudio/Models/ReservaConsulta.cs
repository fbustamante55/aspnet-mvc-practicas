using System;

namespace casodestudio.Models
{
    public class ReservaConsulta
    {
        public DateTime FechaReserva { get; set; }
        public decimal MontoTotal { get; set; }
        public string DescripcionTipo { get; set; }
        public string NumeroHabitacion { get; set; }
    }
}
