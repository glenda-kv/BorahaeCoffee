using System;
using BorahaeCoffee.Clases;

namespace BorahaeCoffee.Clases
{
    // ============================================================
    //  INTEGRANTE 3 - Mihael
    //  ESTRUCTURA: Lista Doblemente Enlazada
    //  MODULO: Historial de Ventas
    // ============================================================
    internal class HistorialVentas
    {
        NodoVenta cabeza = null;

        public void RegistrarVenta(Pedido pedido)
        {
            Venta venta = new Venta();

            venta.NumeroPedido = pedido.NumeroPedido;

            venta.NombreCliente = pedido.NombreCliente;

            venta.Producto = pedido.ProductoSolicitado;

            venta.Total = pedido.Total;

            venta.Fecha = DateTime.Now.ToString("dd/MM/yyyy HH:mm");

            NodoVenta nuevo = new NodoVenta();

            nuevo.Dato = venta;

            if (cabeza == null)
            {
                cabeza = nuevo;
            }
            else
            {
                NodoVenta aux = cabeza;
                while (aux.Siguiente != null)
                {
                    aux = aux.Siguiente;
                }
                aux.Siguiente = nuevo;
                nuevo.Anterior = aux;
            }

            Console.WriteLine($"  ✔ Venta #{venta.NumeroPedido} registrada en historial.");
        }

        public void MostrarHistorialAdelante()
        {
            Console.WriteLine("\n  ╔══════════════════════════════════════════════════╗");
            Console.WriteLine("  ║        HISTORIAL DE VENTAS (▶ ADELANTE)          ║");
            Console.WriteLine("  ╚══════════════════════════════════════════════════╝");

            if (cabeza == null) 
            { 
                Console.WriteLine("  ⚠  No hay ventas registradas."); 
                return; 
            }

            NodoVenta aux = cabeza;
            int i = 1;
            while (aux != null)
            {
                Console.WriteLine($"  {i}. {aux.Dato}");
                aux = aux.Siguiente;
                i++;
            }
        }

        public void MostrarHistorialAtras()
        {
            Console.WriteLine("\n  ╔══════════════════════════════════════════════════╗");
            Console.WriteLine("  ║        HISTORIAL DE VENTAS (◀ ATRAS)             ║");
            Console.WriteLine("  ╚══════════════════════════════════════════════════╝");

            if (cabeza == null) 
            { 
                Console.WriteLine("  ⚠  No hay ventas registradas."); 
                return; 
            }

            NodoVenta aux = cabeza;
            while (aux.Siguiente != null) aux = aux.Siguiente;

            int i = 1;
            while (aux != null)
            {
                Console.WriteLine($"  {i}. {aux.Dato}");
                aux = aux.Anterior;
                i++;
            }
        }

        public void BuscarVenta()
        {
            Console.WriteLine("\n  ╔══════════════════════════════╗");
            Console.WriteLine("  ║       BUSCAR VENTA           ║");
            Console.WriteLine("  ╚══════════════════════════════╝");

            if (cabeza == null) 
            {
                Console.WriteLine("  ⚠  No hay ventas registradas."); 
                return; 
            }

            Console.Write("  Numero de pedido : ");
            int num = int.Parse(Console.ReadLine());

            NodoVenta aux = cabeza;
            while (aux != null)
            {
                if (aux.Dato.NumeroPedido == num)
                {
                    Console.WriteLine($"  ✔ {aux.Dato}");
                    return;
                }
                aux = aux.Siguiente;
            }
            Console.WriteLine("  ✘ Venta no encontrada.");
        }

        public double TotalVendido()
        {
            double total = 0;
            NodoVenta aux = cabeza;
            while (aux != null) 
            { 
                total += aux.Dato.Total; 
                aux = aux.Siguiente; 
            }
            return total;
        }

        public int CantidadVentas()
        {
            int cont = 0;
            NodoVenta aux = cabeza;
            while (aux != null) 
            { 
                cont++; 
                aux = aux.Siguiente; 
            }
            return cont;
        }
    }
}
