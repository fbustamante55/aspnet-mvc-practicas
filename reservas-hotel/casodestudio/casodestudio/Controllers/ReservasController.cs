using System;
using System.Linq;
using System.Web.Mvc;
using casodestudio.Models;

namespace casodestudio.Controllers
{
    public class ReservasController : Controller
    {
        private readonly ReservasDatos datos = new ReservasDatos();

        [HttpGet]
        public ActionResult Registro()
        {
            CargarTipos();
            return View(new Reserva());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Registro(Reserva reserva)
        {
            ReemplazarErrorDeConversion("MontoTotal", "El monto total debe ser un valor numérico.");
            ReemplazarErrorDeConversion("TipoHabitacion", "El tipo de habitación seleccionado no es válido.");

            if (ModelState.IsValid)
            {
                try
                {
                    int resultado = datos.Registrar(reserva);

                    if (resultado == ReservasDatos.Registrada)
                    {
                        TempData["Mensaje"] = "La reserva de la habitación " + reserva.NumeroHabitacion.Trim() + " se registró correctamente.";
                        return RedirectToAction("Registro");
                    }

                    if (resultado == ReservasDatos.TipoNoExiste)
                        ModelState.AddModelError("TipoHabitacion", "El tipo de habitación seleccionado no existe en la base de datos.");
                    else if (resultado == ReservasDatos.LimiteAlcanzado)
                        ModelState.AddModelError("TipoHabitacion", "Ya existen 3 reservas para este tipo de habitación. No se pueden registrar más.");
                }
                catch (Exception)
                {
                    ViewBag.Error = "Ocurrió un error al registrar la reserva. Intente nuevamente.";
                }
            }

            CargarTipos();
            return View(reserva);
        }

        [HttpGet]
        public ActionResult Consulta()
        {
            try
            {
                return View(datos.ObtenerReservas());
            }
            catch (Exception)
            {
                ViewBag.Error = "Ocurrió un error al consultar las reservas.";
                return View(new System.Collections.Generic.List<ReservaConsulta>());
            }
        }

        // Reemplaza el mensaje en inglés que genera MVC cuando el valor no se puede convertir al tipo del campo
        private void ReemplazarErrorDeConversion(string campo, string mensaje)
        {
            ModelState estado;
            if (ModelState.TryGetValue(campo, out estado) && estado.Errors.Any(e => e.ErrorMessage.StartsWith("The value")))
            {
                estado.Errors.Clear();
                estado.Errors.Add(mensaje);
            }
        }

        private void CargarTipos()
        {
            try
            {
                ViewBag.Tipos = new SelectList(datos.ObtenerTipos(), "Codigo", "DescripcionTipo");
            }
            catch (Exception)
            {
                ViewBag.Tipos = new SelectList(new TipoHabitacion[0], "Codigo", "DescripcionTipo");
                ViewBag.Error = "No fue posible cargar los tipos de habitación.";
            }
        }
    }
}
