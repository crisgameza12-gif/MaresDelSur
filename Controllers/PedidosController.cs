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
    public class PedidosController : Controller
    {
        private MaresDelSurDBEntities db = new MaresDelSurDBEntities();

        // ==========================================
        // VISTA DEL MENÚ DIGITAL Y CARRITO
        // ==========================================

        // GET: Pedidos/Menu
        public ActionResult Menu()
        {
            ViewBag.Clientes = new SelectList(db.Clientes, "IdCliente", "Nombre");
            ViewBag.Mesas = db.Mesas.ToList();
            var platos = db.Platos.ToList();

            return View(platos);
        }

        // POST: Pedidos/GuardarPedido (Invocado desde AJAX en el menú)
        [HttpPost]
        public ActionResult GuardarPedido(PedidoDTO pedidoDto)
        {
            try
            {
                if (pedidoDto == null || pedidoDto.Detalles == null || !pedidoDto.Detalles.Any())
                {
                    return Json(new { success = false, message = "El carrito está vacío." });
                }

                // 1. Calcular el total y crear el Encabezado del Pedido
                decimal totalPedido = pedidoDto.Detalles.Sum(d => d.Cantidad * d.PrecioUnitario);

                Pedido nuevoPedido = new Pedido
                {
                    IdCliente = pedidoDto.IdCliente,
                    IdMesa = pedidoDto.IdMesa,
                    FechaPedido = DateTime.Now,
                    TipoPedido = pedidoDto.TipoPedido ?? "Local",
                    Estado = "Pendiente",
                    Total = totalPedido
                };

                db.Pedidos.Add(nuevoPedido);
                db.SaveChanges(); // Guardar para generar el IdPedido autoincremental

                // 2. Crear los Detalles del Pedido asignando el Subtotal
                foreach (var item in pedidoDto.Detalles)
                {
                    DetallePedido detalle = new DetallePedido
                    {
                        IdPedido = nuevoPedido.IdPedido,
                        IdPlato = item.IdPlato,
                        Cantidad = item.Cantidad,
                        PrecioUnitario = item.PrecioUnitario,

                        // CALCULAR Y ASIGNAR EL SUBTOTAL AQUÍ:
                        Subtotal = item.Cantidad * item.PrecioUnitario
                    };

                    db.DetallePedidoes.Add(detalle);
                }

                db.SaveChanges();

                return Json(new { success = true, idPedido = nuevoPedido.IdPedido });
            }
            catch (Exception ex)
            {
                // Si la excepción tiene un detalle interno, lo mostramos para facilitar la lectura
                string mensajeError = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
                return Json(new { success = false, message = "Error interno: " + mensajeError });
            }
        }

        // ==========================================
        // CRUD ESTÁNDAR
        // ==========================================

        // GET: Pedidos
        public ActionResult Index()
        {
            var pedidos = db.Pedidos.Include(p => p.Cliente).Include(p => p.Mesa);
            return View(pedidos.ToList());
        }

        // GET: Pedidos/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Pedido pedido = db.Pedidos.Find(id);
            if (pedido == null)
            {
                return HttpNotFound();
            }
            return View(pedido);
        }

        // GET: Pedidos/Create
        public ActionResult Create()
        {
            ViewBag.IdCliente = new SelectList(db.Clientes, "IdCliente", "Cedula");
            ViewBag.IdMesa = new SelectList(db.Mesas, "IdMesa", "Estado");
            return View();
        }

        // POST: Pedidos/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "IdPedido,IdCliente,IdMesa,FechaPedido,TipoPedido,Estado,Total")] Pedido pedido)
        {
            if (ModelState.IsValid)
            {
                db.Pedidos.Add(pedido);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            ViewBag.IdCliente = new SelectList(db.Clientes, "IdCliente", "Cedula", pedido.IdCliente);
            ViewBag.IdMesa = new SelectList(db.Mesas, "IdMesa", "Estado", pedido.IdMesa);
            return View(pedido);
        }

        // GET: Pedidos/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Pedido pedido = db.Pedidos.Find(id);
            if (pedido == null)
            {
                return HttpNotFound();
            }
            ViewBag.IdCliente = new SelectList(db.Clientes, "IdCliente", "Cedula", pedido.IdCliente);
            ViewBag.IdMesa = new SelectList(db.Mesas, "IdMesa", "Estado", pedido.IdMesa);
            return View(pedido);
        }

        // POST: Pedidos/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "IdPedido,IdCliente,IdMesa,FechaPedido,TipoPedido,Estado,Total")] Pedido pedido)
        {
            if (ModelState.IsValid)
            {
                db.Entry(pedido).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            ViewBag.IdCliente = new SelectList(db.Clientes, "IdCliente", "Cedula", pedido.IdCliente);
            ViewBag.IdMesa = new SelectList(db.Mesas, "IdMesa", "Estado", pedido.IdMesa);
            return View(pedido);
        }

        // GET: Pedidos/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Pedido pedido = db.Pedidos.Find(id);
            if (pedido == null)
            {
                return HttpNotFound();
            }
            return View(pedido);
        }

        // POST: Pedidos/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            Pedido pedido = db.Pedidos.Find(id);
            db.Pedidos.Remove(pedido);
            db.SaveChanges();
            return RedirectToAction("Index");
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

    // ==========================================
    // CLASES AUXILIARES (DTOs para recibir AJAX)
    // ==========================================
    public class PedidoDTO
    {
        public int? IdCliente { get; set; }
        public int? IdMesa { get; set; }
        public string TipoPedido { get; set; }
        public List<DetallePedidoDTO> Detalles { get; set; }
    }

    public class DetallePedidoDTO
    {
        public int IdPlato { get; set; }
        public int Cantidad { get; set; }
        public decimal PrecioUnitario { get; set; }
    }
}