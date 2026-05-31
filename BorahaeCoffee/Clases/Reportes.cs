using System;
using BorahaeCoffee.Clases;

namespace BorahaeCoffee.Clases
{
    // ============================================================
    //  REPORTES GENERALES DEL SISTEMA
    // ============================================================
    internal class Reportes
    {
        public void MostrarReporte(
            GestorProductos productos,
            ColaClientes clientes,
            GestorPedidos pedidos,
            ColaCircularPedidos colaPrep,
            HistorialVentas historial)
        {
            Console.WriteLine("\n  ╔══════════════════════════════════════════════════╗");
            Console.WriteLine("  ║           REPORTE GENERAL DEL SISTEMA            ║");
            Console.WriteLine("  ║              ☕  BORAHAE COFFEE                  ║");
            Console.WriteLine("  ╠══════════════════════════════════════════════════╣");
            Console.WriteLine($"  ║  Productos registrados   : {productos.ContarProductos(),-5}                    ║");
            Console.WriteLine($"  ║  Clientes en espera      : {clientes.ObtenerCantidad(),-5}                    ║");
            Console.WriteLine($"  ║  Clientes atendidos      : {clientes.TotalAtendidos,-5}                    ║");
            Console.WriteLine($"  ║  Pedidos registrados     : {pedidos.ContarPedidos(),-5}                    ║");
            Console.WriteLine($"  ║  Pedidos en preparacion  : {colaPrep.ContarPedidos(),-5}                    ║");
            Console.WriteLine($"  ║  Ventas finalizadas      : {historial.CantidadVentas(),-5}                    ║");
            Console.WriteLine($"  ║  Total vendido           : Bs {historial.TotalVendido(),-5:F2}                 ║");
            Console.WriteLine("  ╚══════════════════════════════════════════════════╝");
        }
    }
}
