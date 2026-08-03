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
            int totalPedidos = db.Pedidos.Count(); // <--- Agregamos los pedidos
            int totalClientes = db.Clientes.Count();
            int totalMesas = db.Mesas.Count();     // <--- Mantenemos las mesas

            ViewBag.TotalVentas = totalVentas.ToString("N0");
            ViewBag.TotalPedidos = totalPedidos;   // <--- Enviamos pedidos a la vista
            ViewBag.TotalClientes = totalClientes;
            ViewBag.TotalMesas = totalMesas;       // <--- Enviamos mesas a la vista

            // 2. Consulta y cálculo real para las ventas de la semana (Gráfico)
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