using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace MaresdelSurWeb.Controllers
{
    public class DashboardController : Controller
    {
        private MaresDelSurDBEntities db = new MaresDelSurDBEntities();

        public ActionResult Index()
        {
            // 1. Totales para las tarjetas KPI
            decimal totalVentas = db.Facturas.Any() ? db.Facturas.Sum(f => f.Total) : 0;
            int totalPedidos = db.Pedidos.Count(); 
            int totalClientes = db.Clientes.Count();
            int totalMesas = db.Mesas.Count();     

            ViewBag.TotalVentas = totalVentas.ToString("N0");
            ViewBag.TotalPedidos = totalPedidos;  
            ViewBag.TotalClientes = totalClientes;
            ViewBag.TotalMesas = totalMesas;       

            
            var ventasPorDia = new decimal[7];
            var facturas = db.Facturas.ToList();

            foreach (var f in facturas)
            {
                int dia = (int)f.FechaFactura.DayOfWeek;
                int index = (dia == 0) ? 6 : dia - 1;

                ventasPorDia[index] += f.Total;
            }

            ViewBag.DatosVentas = string.Join(",", ventasPorDia);

            return View();
        }
    }
}