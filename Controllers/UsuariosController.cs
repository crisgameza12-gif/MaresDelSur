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
    public class UsuariosController : Controller
    {
        private MaresDelSurDBEntities db = new MaresDelSurDBEntities();

        // GET: Usuarios
        public ActionResult Index()
        {
            var usuarios = db.Usuarios.Include(u => u.Role);
            return View(usuarios.ToList());
        }
        // GET: Usuarios/Login
        public ActionResult Login()
        {
            ViewBag.IdRol = new SelectList(db.Roles, "IdRol", "NombreRol");
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Login(string Usuario1, string Contrasena, int IdRol)
        {
            var usuario = db.Usuarios.FirstOrDefault(u =>
                u.Usuario1 == Usuario1 &&
                u.Contrasena == Contrasena &&
                u.IdRol == IdRol);

            if (usuario != null)
            {
                Session["Usuario"] = usuario.Nombre;
                Session["IdUsuario"] = usuario.IdUsuario;
                Session["Rol"] = usuario.IdRol;

                return RedirectToAction("Index", "Home");
            }

            ViewBag.IdRol = new SelectList(db.Roles, "IdRol", "NombreRol");
            ViewBag.Error = "Usuario o contraseña incorrectos.";

            return View();
        }

        // GET: Usuarios/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Usuario usuario = db.Usuarios.Find(id);
            if (usuario == null)
            {
                return HttpNotFound();
            }
            return View(usuario);
        }

        // GET: Usuarios/Create
        public ActionResult Create()
        {
            ViewBag.IdRol = new SelectList(db.Roles, "IdRol", "NombreRol");
            return View();
        }

        // POST: Usuarios/Create
        // Para protegerse de ataques de publicación excesiva, habilite las propiedades específicas a las que quiere enlazarse. Para obtener 
        // más detalles, vea https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "IdUsuario,IdRol,Nombre,Apellidos,Correo,Telefono,Usuario1,Contrasena,Estado,FechaRegistro")] Usuario usuario)
        {
            if (ModelState.IsValid)
            {
                db.Usuarios.Add(usuario);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            ViewBag.IdRol = new SelectList(db.Roles, "IdRol", "NombreRol", usuario.IdRol);
            return View(usuario);
        }

        // GET: Usuarios/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Usuario usuario = db.Usuarios.Find(id);
            if (usuario == null)
            {
                return HttpNotFound();
            }
            ViewBag.IdRol = new SelectList(db.Roles, "IdRol", "NombreRol", usuario.IdRol);
            return View(usuario);
        }

        // POST: Usuarios/Edit/5
        // Para protegerse de ataques de publicación excesiva, habilite las propiedades específicas a las que quiere enlazarse. Para obtener 
        // más detalles, vea https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "IdUsuario,IdRol,Nombre,Apellidos,Correo,Telefono,Usuario1,Contrasena,Estado,FechaRegistro")] Usuario usuario)
        {
            if (ModelState.IsValid)
            {
                db.Entry(usuario).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            ViewBag.IdRol = new SelectList(db.Roles, "IdRol", "NombreRol", usuario.IdRol);
            return View(usuario);
        }

        // GET: Usuarios/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Usuario usuario = db.Usuarios.Find(id);
            if (usuario == null)
            {
                return HttpNotFound();
            }
            return View(usuario);
        }

        // POST: Usuarios/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            Usuario usuario = db.Usuarios.Find(id);
            db.Usuarios.Remove(usuario);
            db.SaveChanges();
            return RedirectToAction("Index");
        }
        // POST: Usuarios/RecuperarContrasena
        [HttpPost]
        public JsonResult RecuperarContrasena(string dato)
        {
            try
            {
                // Buscamos si el usuario (Usuario1) o el correo coincide en la base de datos
                var usuarioEncontrado = db.Usuarios.FirstOrDefault(u => u.Usuario1 == dato || u.Correo == dato);

                if (usuarioEncontrado == null)
                {
                    return Json(new { success = false, message = "No se encontró ningún usuario registrado con ese nombre de usuario o correo." });
                }

                // Aquí puedes programar opcionalmente el envío de correo real usando System.Net.Mail
                // si deseas enviarle su contraseña actual o un enlace de recuperación.

                // Modificación temporal solo para pruebas locales:
                return Json(new { success = true, message = "Tu contraseña es: " + usuarioEncontrado.Contrasena });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Error interno del servidor: " + ex.Message });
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
