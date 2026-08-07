using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using MaresdelSurWeb;

namespace MaresdelSurWeb.Controllers
{
    public class PlatosController : Controller
    {
        private MaresDelSurDBEntities db = new MaresDelSurDBEntities();

        // GET: Platos
        public ActionResult Index()
        {
            var platos = db.Platos.Include(p => p.Categoria);
            return View(platos.ToList());
        }

        // GET: Platos/MenuDigital
        public ActionResult MenuDigital()
        {
            var platos = db.Platos.Include(p => p.Categoria).Where(p => p.Disponible).ToList();
            ViewBag.Categorias = db.Categorias.ToList();
            return View(platos);
        }

        // GET: Platos/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Plato plato = db.Platos.Find(id);
            if (plato == null)
            {
                return HttpNotFound();
            }
            return View(plato);
        }

        // GET: Platos/Create
        public ActionResult Create()
        {
            ViewBag.IdCategoria = new SelectList(db.Categorias, "IdCategoria", "Nombre");
            return View();
        }

        // POST: Platos/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "IdPlato,IdCategoria,Nombre,Descripcion,Precio,Disponible,Especial")] Plato plato, HttpPostedFileBase imagenFile)
        {
            if (ModelState.IsValid)
            {
                if (imagenFile != null && imagenFile.ContentLength > 0)
                {
                    string nombreLimpio = Path.GetFileNameWithoutExtension(imagenFile.FileName);
                    string extension = Path.GetExtension(imagenFile.FileName);
                    string nombreUnico = nombreLimpio + "_" + DateTime.Now.ToString("yyyyMMddHHmmss") + extension;

                    string carpetaVirtual = "~/Uploads/Platos/";
                    string carpetaFisica = Server.MapPath(carpetaVirtual);

                    if (!Directory.Exists(carpetaFisica))
                    {
                        Directory.CreateDirectory(carpetaFisica);
                    }

                    string rutaGuardado = Path.Combine(carpetaFisica, nombreUnico);
                    imagenFile.SaveAs(rutaGuardado);

                    plato.Imagen = carpetaVirtual + nombreUnico;
                }

                db.Platos.Add(plato);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            ViewBag.IdCategoria = new SelectList(db.Categorias, "IdCategoria", "Nombre", plato.IdCategoria);
            return View(plato);
        }

        // GET: Platos/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Plato plato = db.Platos.Find(id);
            if (plato == null)
            {
                return HttpNotFound();
            }
            ViewBag.IdCategoria = new SelectList(db.Categorias, "IdCategoria", "Nombre", plato.IdCategoria);
            return View(plato);
        }

        // POST: Platos/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "IdPlato,IdCategoria,Nombre,Descripcion,Precio,Imagen,Disponible,Especial")] Plato plato, HttpPostedFileBase imagenFile)
        {
            if (ModelState.IsValid)
            {
                if (imagenFile != null && imagenFile.ContentLength > 0)
                {
                    string nombreLimpio = Path.GetFileNameWithoutExtension(imagenFile.FileName);
                    string extension = Path.GetExtension(imagenFile.FileName);
                    string nombreUnico = nombreLimpio + "_" + DateTime.Now.ToString("yyyyMMddHHmmss") + extension;

                    string carpetaVirtual = "~/Uploads/Platos/";
                    string carpetaFisica = Server.MapPath(carpetaVirtual);

                    if (!Directory.Exists(carpetaFisica))
                    {
                        Directory.CreateDirectory(carpetaFisica);
                    }

                    string rutaGuardado = Path.Combine(carpetaFisica, nombreUnico);
                    imagenFile.SaveAs(rutaGuardado);

                    if (!string.IsNullOrEmpty(plato.Imagen))
                    {
                        string rutaAnterior = Server.MapPath(plato.Imagen);
                        if (System.IO.File.Exists(rutaAnterior))
                        {
                            System.IO.File.Delete(rutaAnterior);
                        }
                    }

                    plato.Imagen = carpetaVirtual + nombreUnico;
                }

                db.Entry(plato).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            ViewBag.IdCategoria = new SelectList(db.Categorias, "IdCategoria", "Nombre", plato.IdCategoria);
            return View(plato);
        }

        // GET: Platos/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Plato plato = db.Platos.Find(id);
            if (plato == null)
            {
                return HttpNotFound();
            }
            return View(plato);
        }

        // POST: Platos/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            // 1. Buscar el plato que se quiere eliminar
            Plato plato = db.Platos.Find(id);

            if (plato != null)
            {
                // 2. Eliminar primero los detalles de pedidos asociados para evitar conflicto de llave foránea
                var detallesAsociados = db.DetallePedidoes.Where(d => d.IdPlato == id).ToList();
                if (detallesAsociados.Any())
                {
                    db.DetallePedidoes.RemoveRange(detallesAsociados);
                }

                // 3. Borrar la imagen física del servidor si existe
                if (!string.IsNullOrEmpty(plato.Imagen))
                {
                    string rutaArchivo = Server.MapPath(plato.Imagen);
                    if (System.IO.File.Exists(rutaArchivo))
                    {
                        System.IO.File.Delete(rutaArchivo);
                    }
                }

                // 4. Remover el plato de la base de datos y guardar cambios
                db.Platos.Remove(plato);
                db.SaveChanges();
            }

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