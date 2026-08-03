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
    public class ClientesController : Controller
    {
        private MaresDelSurDBEntities db = new MaresDelSurDBEntities();

        // GET: Clientes
        public ActionResult Index()
        {
            return View(db.Clientes.ToList());
        }

        // GET: Clientes/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Cliente cliente = db.Clientes.Find(id);
            if (cliente == null)
            {
                return HttpNotFound();
            }
            return View(cliente);
        }

        // GET: Clientes/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: Clientes/Create
        // Para protegerse de ataques de publicación excesiva, habilite las propiedades específicas a las que quiere enlazarse. Para obtener 
        // más detalles, vea https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]

        public ActionResult Create([Bind(Include = "IdCliente,Cedula,Nombre,Apellidos,Telefono,Correo,Direccion,Estado")] Cliente cliente)
        {
            if (ModelState.IsValid)
            {
                // 💡 Asignamos la fecha actual antes de guardar
                cliente.FechaRegistro = DateTime.Now;

                db.Clientes.Add(cliente);
                db.SaveChanges();

                // Asignamos el mensaje de éxito para que aparezca en la vista
                TempData["MensajeExito"] = "¡Cliente registrado con éxito!";

                // Recargamos la misma vista limpia de creación
                return RedirectToAction("Create");
            }

            return View(cliente);
        }
        // GET: Clientes/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Cliente cliente = db.Clientes.Find(id);
            if (cliente == null)
            {
                return HttpNotFound();
            }
            return View(cliente);
        }

        // POST: Clientes/Edit/5
        // Para protegerse de ataques de publicación excesiva, habilite las propiedades específicas a las que quiere enlazarse. Para obtener 
        // más detalles, vea https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "IdCliente,Cedula,Nombre,Apellidos,Telefono,Correo,Direccion,FechaRegistro,Estado")] Cliente cliente)
        {
            if (ModelState.IsValid)
            {
                db.Entry(cliente).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(cliente);
        }

        // GET: Clientes/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Cliente cliente = db.Clientes.Find(id);
            if (cliente == null)
            {
                return HttpNotFound();
            }
            return View(cliente);
        }

        // POST: Clientes/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            try
            {
                Cliente cliente = db.Clientes.Find(id);
                if (cliente == null)
                {
                    return HttpNotFound();
                }

                // 1. Obtener los IDs de los pedidos de este cliente (Corregido a .Select(p => p.Id))
                var idsPedidos = db.Pedidos.Where(p => p.IdCliente == id).Select(p => p.IdPedido).ToList();

                // 2. Buscar y eliminar los Detalles de Pedido
                var detallesRelacionados = db.DetallePedidoes.Where(d => idsPedidos.Contains(d.IdPedido)).ToList();
                if (detallesRelacionados.Any())
                {
                    db.DetallePedidoes.RemoveRange(detallesRelacionados);
                    db.SaveChanges(); // Guardar cambios para liberar los pedidos
                }

                // 3. Buscar y eliminar los Pedidos del cliente
                var pedidosRelacionados = db.Pedidos.Where(p => p.IdCliente == id).ToList();
                if (pedidosRelacionados.Any())
                {
                    db.Pedidos.RemoveRange(pedidosRelacionados);
                    db.SaveChanges(); // Guardar cambios para liberar el cliente
                }

                // 4. Finalmente, eliminar el Cliente
                db.Clientes.Remove(cliente);
                db.SaveChanges();

                return RedirectToAction("Index");
            }
            catch (System.Data.Entity.Infrastructure.DbUpdateException ex)
            {
                string mensajeError = ex.InnerException?.InnerException?.Message ?? ex.Message;
                ModelState.AddModelError("", "Error al eliminar: " + mensajeError);

                Cliente cliente = db.Clientes.Find(id);
                return View("Delete", cliente);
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
