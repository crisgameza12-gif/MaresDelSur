using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using MaresdelSurWeb;

namespace MaresdelSurWeb.Controllers
{
    public class ReservacionesController : Controller
    {
        private MaresDelSurDBEntities db = new MaresDelSurDBEntities();

        // GET: Reservaciones
        public ActionResult Index()
        {
            var reservaciones = db.Reservaciones
                                  .Include(r => r.Cliente)
                                  .Include(r => r.Mesa)
                                  .OrderByDescending(r => r.FechaHora)
                                  .ToList();

            return View(reservaciones);
        }

        // GET: Reservaciones/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            Reservacione reservacion = db.Reservaciones
                                         .Include(r => r.Cliente)
                                         .Include(r => r.Mesa)
                                         .FirstOrDefault(r => r.IdReserva == id);

            if (reservacion == null)
            {
                return HttpNotFound();
            }

            return View(reservacion);
        }

        // GET: Reservaciones/Create
        public ActionResult Create()
        {
            ViewBag.IdCliente = new SelectList(db.Clientes, "IdCliente", "Nombre");
            ViewBag.IdMesa = new SelectList(db.Mesas, "IdMesa", "NumeroMesa");
            return View();
        }

        // POST: Reservaciones/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Reservacione reservacion)
        {
            if (ModelState.IsValid)
            {
                reservacion.FechaRegistro = DateTime.Now;
                if (string.IsNullOrEmpty(reservacion.Estado))
                {
                    reservacion.Estado = "Pendiente";
                }

                db.Reservaciones.Add(reservacion);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            ViewBag.IdCliente = new SelectList(db.Clientes, "IdCliente", "Nombre", reservacion.IdCliente);
            ViewBag.IdMesa = new SelectList(db.Mesas, "IdMesa", "NumeroMesa", reservacion.IdMesa);
            return View(reservacion);
        }

        // GET: Reservaciones/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null || id <= 0)
            {
                // Redirige al Index en lugar de dar error 400
                return RedirectToAction("Index");
            }

            Reservacione reservacion = db.Reservaciones.Find(id);
            if (reservacion == null)
            {
                return HttpNotFound();
            }

            ViewBag.IdCliente = new SelectList(db.Clientes, "IdCliente", "Nombre", reservacion.IdCliente);
            ViewBag.IdMesa = new SelectList(db.Mesas, "IdMesa", "NumeroMesa", reservacion.IdMesa);

            return View(reservacion);
        }

        // POST: Reservaciones/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Reservacione reservacion)
        {
            if (ModelState.IsValid)
            {
                var itemBD = db.Reservaciones.Find(reservacion.IdReserva);
                if (itemBD != null)
                {
                    itemBD.IdCliente = reservacion.IdCliente;
                    itemBD.IdMesa = reservacion.IdMesa;
                    itemBD.FechaHora = reservacion.FechaHora;
                    itemBD.CantidadPersonas = reservacion.CantidadPersonas;
                    itemBD.Estado = reservacion.Estado;
                    itemBD.Observaciones = reservacion.Observaciones;

                    db.Entry(itemBD).State = EntityState.Modified;
                    db.SaveChanges();
                    return RedirectToAction("Index");
                }
            }

            ViewBag.IdCliente = new SelectList(db.Clientes, "IdCliente", "Nombre", reservacion.IdCliente);
            ViewBag.IdMesa = new SelectList(db.Mesas, "IdMesa", "NumeroMesa", reservacion.IdMesa);
            return View(reservacion);
        }

        // GET: Reservaciones/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            Reservacione reservacion = db.Reservaciones
                                         .Include(r => r.Cliente)
                                         .Include(r => r.Mesa)
                                         .FirstOrDefault(r => r.IdReserva == id);

            if (reservacion == null)
            {
                return HttpNotFound();
            }

            return View(reservacion);
        }

        // POST: Reservaciones/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            Reservacione reservacion = db.Reservaciones.Find(id);
            if (reservacion != null)
            {
                db.Reservaciones.Remove(reservacion);
                db.SaveChanges();
            }
            return RedirectToAction("Index");
        }

        // Mantener opcionalmente si se usa mediante AJAX
        [HttpPost]
        public ActionResult Guardar(Reservacione reservacion)
        {
            try
            {
                if (reservacion.IdReserva <= 0)
                {
                    reservacion.FechaRegistro = DateTime.Now;
                    if (string.IsNullOrEmpty(reservacion.Estado))
                    {
                        reservacion.Estado = "Pendiente";
                    }
                    db.Reservaciones.Add(reservacion);
                }
                else
                {
                    var itemBD = db.Reservaciones.Find(reservacion.IdReserva);
                    if (itemBD != null)
                    {
                        itemBD.IdCliente = reservacion.IdCliente;
                        itemBD.IdMesa = reservacion.IdMesa;
                        itemBD.FechaHora = reservacion.FechaHora;
                        itemBD.CantidadPersonas = reservacion.CantidadPersonas;
                        itemBD.Estado = reservacion.Estado;
                        itemBD.Observaciones = reservacion.Observaciones;

                        db.Entry(itemBD).State = EntityState.Modified;
                    }
                    else
                    {
                        return Json(new { success = false, message = "No se encontró el registro a editar." });
                    }
                }

                db.SaveChanges();
                return Json(new { success = true, message = "Reservación guardada con éxito." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Error al guardar: " + ex.Message });
            }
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