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
    public class FacturasController : Controller
    {
        private MaresDelSurDBEntities db = new MaresDelSurDBEntities();

        // GET: Facturas
        public ActionResult Index()
        {
            var facturas = db.Facturas.Include(f => f.Cliente).Include(f => f.MetodosPago).Include(f => f.Pedido).Include(f => f.Usuario);
            return View(facturas.ToList());
        }

        // GET: Facturas/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Factura factura = db.Facturas.Find(id);
            if (factura == null)
            {
                return HttpNotFound();
            }
            return View(factura);
        }

        // GET: Facturas/ObtenerDatosPedido/5
        [HttpGet]
        public JsonResult ObtenerDatosPedido(int id)
        {
            var pedido = db.Pedidos.Find(id);
            if (pedido == null)
            {
                return Json(null, JsonRequestBehavior.AllowGet);
            }

            decimal subtotal = Math.Round(pedido.Total.HasValue ? pedido.Total.Value : 0m, 0);
            decimal iva = Math.Round(subtotal * 0.13m, 0);
            decimal totalFinal = subtotal + iva;

            var datos = new
            {
                subtotal = subtotal,
                iva = iva,
                descuento = 0,
                total = totalFinal
            };

            return Json(datos, JsonRequestBehavior.AllowGet);
        }

        // GET: Facturas/Create
        public ActionResult Create()
        {
            ViewBag.IdCliente = new SelectList(db.Clientes, "IdCliente", "Cedula");
            ViewBag.IdMetodoPago = new SelectList(db.MetodosPagoes, "IdMetodoPago", "NombreMetodo");

            var listaPedidosCreate = db.Pedidos.ToList().Select(p => new {
                IdPedido = p.IdPedido,
                Descripcion = "Pedido #" + p.IdPedido + " (" + p.TipoPedido + ")"
            });
            ViewBag.IdPedido = new SelectList(listaPedidosCreate, "IdPedido", "Descripcion");

            ViewBag.IdUsuario = new SelectList(db.Usuarios, "IdUsuario", "Nombre");
            return View();
        }

        // POST: Facturas/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "IdFactura,NumeroFactura,IdPedido,IdCliente,IdUsuario,IdMetodoPago,FechaFactura,Subtotal,IVA,Descuento,Total,Estado")] Factura factura)
        {
            if (ModelState.IsValid)
            {
                db.Facturas.Add(factura);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            ViewBag.IdCliente = new SelectList(db.Clientes, "IdCliente", "Cedula", factura.IdCliente);
            ViewBag.IdMetodoPago = new SelectList(db.MetodosPagoes, "IdMetodoPago", "NombreMetodo", factura.IdMetodoPago);

            var listaPedidosCreatePost = db.Pedidos.ToList().Select(p => new {
                IdPedido = p.IdPedido,
                Descripcion = "Pedido #" + p.IdPedido + " (" + p.TipoPedido + ")"
            });
            ViewBag.IdPedido = new SelectList(listaPedidosCreatePost, "IdPedido", "Descripcion", factura.IdPedido);

            ViewBag.IdUsuario = new SelectList(db.Usuarios, "IdUsuario", "Nombre", factura.IdUsuario);
            return View(factura);
        }

        // GET: Facturas/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Factura factura = db.Facturas.Find(id);
            if (factura == null)
            {
                return HttpNotFound();
            }
            ViewBag.IdCliente = new SelectList(db.Clientes, "IdCliente", "Cedula", factura.IdCliente);
            ViewBag.IdMetodoPago = new SelectList(db.MetodosPagoes, "IdMetodoPago", "NombreMetodo", factura.IdMetodoPago);

            var listaPedidosEdit = db.Pedidos.ToList().Select(p => new {
                IdPedido = p.IdPedido,
                Descripcion = "Pedido #" + p.IdPedido + " (" + p.TipoPedido + ")"
            });
            ViewBag.IdPedido = new SelectList(listaPedidosEdit, "IdPedido", "Descripcion", factura.IdPedido);

            ViewBag.IdUsuario = new SelectList(db.Usuarios, "IdUsuario", "Nombre", factura.IdUsuario);
            return View(factura);
        }

        // POST: Facturas/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "IdFactura,NumeroFactura,IdPedido,IdCliente,IdUsuario,IdMetodoPago,FechaFactura,Subtotal,IVA,Descuento,Total,Estado")] Factura factura)
        {
            if (ModelState.IsValid)
            {
                db.Entry(factura).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            ViewBag.IdCliente = new SelectList(db.Clientes, "IdCliente", "Cedula", factura.IdCliente);
            ViewBag.IdMetodoPago = new SelectList(db.MetodosPagoes, "IdMetodoPago", "NombreMetodo", factura.IdMetodoPago);

            var listaPedidosEditPost = db.Pedidos.ToList().Select(p => new {
                IdPedido = p.IdPedido,
                Descripcion = "Pedido #" + p.IdPedido + " (" + p.TipoPedido + ")"
            });
            ViewBag.IdPedido = new SelectList(listaPedidosEditPost, "IdPedido", "Descripcion", factura.IdPedido);

            ViewBag.IdUsuario = new SelectList(db.Usuarios, "IdUsuario", "Nombre", factura.IdUsuario);
            return View(factura);
        }

        // GET: Facturas/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Factura factura = db.Facturas.Find(id);
            if (factura == null)
            {
                return HttpNotFound();
            }
            return View(factura);
        }

        // POST: Facturas/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            Factura factura = db.Facturas.Find(id);
            db.Facturas.Remove(factura);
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
}