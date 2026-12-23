using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;
using Practica_2.Models;

namespace Practica_2.Controllers
{
    public class MascotasController : Controller
    {
        private const int MaximoPorEspecie = 2;

        private readonly Practica2Context db = new Practica2Context();

        // GET: Mascotas/Registro
        public ActionResult Registro()
        {
            CargarClientes(null);
            return View();
        }

        // POST: Mascotas/Registro
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Registro([Bind(Include = "Nombre,Especie,Raza,Peso,IdCliente")] Mascota mascota)
        {
            if (ModelState.IsValid)
            {
                mascota.Nombre = mascota.Nombre.Trim();
                mascota.Especie = mascota.Especie.Trim();
                mascota.Raza = mascota.Raza.Trim();

                if (!db.Clientes.Any(c => c.IdCliente == mascota.IdCliente))
                {
                    ModelState.AddModelError("IdCliente", "El cliente seleccionado no existe.");
                }
                else
                {
                    // Restricción: no más de 2 mascotas de la misma especie
                    // (la intercalación de SQL Server no distingue mayúsculas: "Perro" = "perro")
                    int cantidad = db.Mascotas.Count(m => m.Especie == mascota.Especie);
                    if (cantidad >= MaximoPorEspecie)
                    {
                        ModelState.AddModelError("Especie", "Ya hay " + MaximoPorEspecie + " mascotas registradas de la especie " + mascota.Especie + ".");
                    }
                }
            }

            if (!ModelState.IsValid)
            {
                CargarClientes(mascota.IdCliente);
                return View(mascota);
            }

            db.Mascotas.Add(mascota);
            db.SaveChanges();

            TempData["Mensaje"] = "Mascota " + mascota.Nombre + " registrada correctamente.";
            return RedirectToAction("Registro");
        }

        // GET: Mascotas/Consulta
        public ActionResult Consulta()
        {
            var mascotas = db.Mascotas
                .Include(m => m.Cliente)
                .OrderBy(m => m.Cliente.Nombre)
                .ThenBy(m => m.Nombre)
                .ToList();

            return View(mascotas);
        }

        private void CargarClientes(long? seleccionado)
        {
            var clientes = db.Clientes
                .Where(c => c.Estado)
                .OrderBy(c => c.Nombre)
                .ToList()
                .Select(c => new { c.IdCliente, Texto = c.Cedula + " - " + c.Nombre });

            ViewBag.Clientes = new SelectList(clientes, "IdCliente", "Texto", seleccionado);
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
