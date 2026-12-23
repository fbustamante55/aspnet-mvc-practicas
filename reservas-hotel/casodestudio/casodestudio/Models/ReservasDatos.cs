using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace casodestudio.Models
{
    public class ReservasDatos
    {
        public const int Registrada = 1;
        public const int TipoNoExiste = -1;
        public const int LimiteAlcanzado = -2;

        private readonly string cadenaConexion =
            ConfigurationManager.ConnectionStrings["CasoEstudio"].ConnectionString;

        public List<TipoHabitacion> ObtenerTipos()
        {
            var tipos = new List<TipoHabitacion>();

            using (var conexion = new SqlConnection(cadenaConexion))
            using (var comando = new SqlCommand("ConsultarTiposHabitaciones", conexion))
            {
                comando.CommandType = CommandType.StoredProcedure;
                conexion.Open();

                using (var lector = comando.ExecuteReader())
                {
                    while (lector.Read())
                    {
                        tipos.Add(new TipoHabitacion
                        {
                            Codigo = lector.GetInt32(0),
                            DescripcionTipo = lector.GetString(1)
                        });
                    }
                }
            }

            return tipos;
        }

        public List<ReservaConsulta> ObtenerReservas()
        {
            var reservas = new List<ReservaConsulta>();

            using (var conexion = new SqlConnection(cadenaConexion))
            using (var comando = new SqlCommand("ConsultarReservas", conexion))
            {
                comando.CommandType = CommandType.StoredProcedure;
                conexion.Open();

                using (var lector = comando.ExecuteReader())
                {
                    while (lector.Read())
                    {
                        reservas.Add(new ReservaConsulta
                        {
                            FechaReserva = lector.GetDateTime(0),
                            MontoTotal = lector.GetDecimal(1),
                            DescripcionTipo = lector.GetString(2),
                            NumeroHabitacion = lector.GetString(3)
                        });
                    }
                }
            }

            return reservas;
        }

        public int Registrar(Reserva reserva)
        {
            using (var conexion = new SqlConnection(cadenaConexion))
            using (var comando = new SqlCommand("RegistrarReserva", conexion))
            {
                comando.CommandType = CommandType.StoredProcedure;
                comando.Parameters.Add("@NumeroHabitacion", SqlDbType.VarChar, 10).Value = reserva.NumeroHabitacion.Trim();
                comando.Parameters.Add("@FechaReserva", SqlDbType.DateTime).Value = DateTime.Now;
                var monto = comando.Parameters.Add("@MontoTotal", SqlDbType.Decimal);
                monto.Precision = 10;
                monto.Scale = 2;
                monto.Value = reserva.MontoTotal.Value;
                comando.Parameters.Add("@TipoHabitacion", SqlDbType.Int).Value = reserva.TipoHabitacion.Value;

                conexion.Open();
                return (int)comando.ExecuteScalar();
            }
        }
    }
}
