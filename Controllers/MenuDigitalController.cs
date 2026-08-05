using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace MaresdelSurWeb.Controllers
{
[AllowAnonymous] 
public class MenuDigitalController : Controller
{
    private MaresDelSurDBEntities db = new MaresDelSurDBEntities();

    // GET: MenuDigital/Menu
    public ActionResult Menu()
    {
        ViewBag.Categorias = db.Categorias.ToList();
        var platosDisponibles = db.Platos.Where(p => p.Disponible).ToList();
        return View(platosDisponibles);
    }

    // DTOs para mapear el JSON enviado por el carrito en JavaScript
    public class ItemPedidoDTO
    {
        public int IdPlato { get; set; }
        public int Cantidad { get; set; }
        public decimal PrecioUnitario { get; set; }
    }

    public class PedidoRequestDTO
    {
        public string NombreCliente { get; set; }
        public string Telefono { get; set; }
        public int? IdMesa { get; set; }
        public List<ItemPedidoDTO> Items { get; set; }
    }

    // POST: MenuDigital/GuardarPedido
    [HttpPost]
    public ActionResult GuardarPedido(PedidoRequestDTO pedidoData)
    {
        if (pedidoData == null || pedidoData.Items == null || !pedidoData.Items.Any())
        {
            return Json(new { success = false, message = "El carrito está vacío." });
        }

        using (var transaction = db.Database.BeginTransaction())
        {
            try
            {
                // 1. Crear la cabecera con los nombres exactos de tus columnas
                var nuevoPedido = new Pedido
                {
                    FechaPedido = DateTime.Now,   
                    TipoPedido = "En Línea",      
                    Estado = "Pendiente",          
                    Total = pedidoData.Items.Sum(i => i.Cantidad * i.PrecioUnitario),
                    IdMesa = pedidoData.IdMesa    
                };

                
                db.Pedidos.Add(nuevoPedido);
                db.SaveChanges();

                
                foreach (var item in pedidoData.Items)
                {
                    var detalle = new DetallePedido
                    {
                        IdPedido = nuevoPedido.IdPedido,
                        IdPlato = item.IdPlato,
                        Cantidad = item.Cantidad,
                        PrecioUnitario = item.PrecioUnitario
                    };

                        
                        db.DetallePedidoes.Add(detalle);
                    }

                db.SaveChanges();
                transaction.Commit(); 

                return Json(new { success = true, message = "¡Pedido registrado con éxito!", idPedido = nuevoPedido.IdPedido });
            }
            catch (Exception ex)
            {
                transaction.Rollback(); 
                return Json(new { success = false, message = "Error al guardar el pedido: " + ex.Message });
            }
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