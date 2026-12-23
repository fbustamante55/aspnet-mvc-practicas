using System.Linq;
using System.Web.Mvc;
using Practica_2.Models;

namespace Practica_2.Controllers
{
    public class ClientesController : Controller
    {
        private readonly Practica2Context db = new Practica2Context();

        // GET: Clientes/Registro
        public ActionResult Registro()
        {
            return View();
        }

        // POST: Clientes/Registro
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Registro([Bind(Include = "Cedula,Nombre,Correo")] Cliente cliente)
        {
            if (ModelState.IsValid)
            {
                cliente.Cedula = cliente.Cedula.Trim();
                cliente.Nombre = cliente.Nombre.Trim();
                cliente.Correo = cliente.Correo.Trim();

                // Restricción: la cédula del cliente no se puede repetir
                if (db.Clientes.Any(c => c.Cedula == cliente.Cedula))
                {
                    ModelState.AddModelError("Cedula", "Ya existe un cliente registrado con esa cédula.");
                }
            }

            if (!ModelState.IsValid)
            {
                return View(cliente);
            }

            // Estado no se pide en el formulario, pero la columna es NOT NULL
            cliente.Estado = true;
            db.Clientes.Add(cliente);
            db.SaveChanges();

            TempData["Mensaje"] = "Cliente " + cliente.Nombre + " registrado correctamente.";
            return RedirectToAction("Registro");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
