using System;
using BorahaeCoffee.Clases;

namespace BorahaeCoffee.Clases
{
    // ============================================================
    //  INTEGRANTE 3 - Mihael
    //  ESTRUCTURA: Lista Enlazada Simple
    //  MODULO: Registro de Pedidos
    // ============================================================
    internal class GestorPedidos
    {
        NodoPedido cabeza = null;
        int contpedido = 1;

        public void CrearPedido(PilaAcciones pila, ColaCircularPedidos preparacion, HistorialVentas historial)
        {
            Console.WriteLine("\n  ╔══════════════════════════════╗");
            Console.WriteLine("  ║       NUEVO PEDIDO           ║");
            Console.WriteLine("  ╚══════════════════════════════╝");

            Pedido pedido = new Pedido();

            pedido.NumeroPedido = contpedido++;

            Console.Write("  Nombre del cliente: ");
            pedido.NombreCliente = Console.ReadLine();

            Console.Write("  Producto solicitado: ");
            pedido.ProductoSolicitado = Console.ReadLine();

            Console.Write("  Cantidad: ");
            pedido.Cantidad = int.Parse(Console.ReadLine());

            Console.Write("  Precio unitario (Bs): ");
            pedido.PrecioUnitario = double.Parse(Console.ReadLine());

            NodoPedido nuevo = new NodoPedido();
            nuevo.Dato = pedido;

            if (cabeza == null)
            {
                cabeza = nuevo;
            }
            else
            {
                NodoPedido aux = cabeza;

                while (aux.Siguiente != null)
                {
                    aux = aux.Siguiente;
                }
                aux.Siguiente = nuevo;
            }

            pila.GuardarAccion($"PEDIDO CREADO:#{pedido.NumeroPedido} - {pedido.NombreCliente}");

            Console.WriteLine($"\n  ✔ Pedido #{pedido.NumeroPedido} registrado | Total: Bs {pedido.Total:F2}");

            Console.Write("\n  ¿Enviar a preparacion? (s/n): ");
            if (Console.ReadLine().ToLower() == "s")
            {
                preparacion.AgregarPedidoPreparacion(pedido);
            }
        }

        public void MostrarPedidos()
        {
            Console.WriteLine("\n  ╔══════════════════════════════════════════════════╗");
            Console.WriteLine("  ║            PEDIDOS REGISTRADOS                   ║");
            Console.WriteLine("  ╚══════════════════════════════════════════════════╝");

            if (cabeza == null) 
            {
                Console.WriteLine("  ⚠  No hay pedidos registrados."); 
                return;
            }

            NodoPedido aux = cabeza;
            int i = 1;
            while (aux != null)
            {
                Console.WriteLine($"  {i}. {aux.Dato}");
                aux = aux.Siguiente;
                i++;
            }
        }

        public void CancelarPedido(PilaAcciones pila)
        {
            Console.WriteLine("\n  ╔══════════════════════════════╗");
            Console.WriteLine("  ║      CANCELAR PEDIDO         ║");
            Console.WriteLine("  ╚══════════════════════════════╝");

            if (cabeza == null) 
            { 
                Console.WriteLine("  ⚠  No hay pedidos registrados."); 
                return; 
            }

            Console.Write("  Numero de pedido a cancelar : ");
            int num = int.Parse(Console.ReadLine());

            if (cabeza.Dato.NumeroPedido == num)
            {
                pila.GuardarAccion($"PEDIDO CANCELADO:#{cabeza.Dato.NumeroPedido}");

                Console.WriteLine($"  ✔ Pedido #{num} cancelado.");

                cabeza = cabeza.Siguiente;
                return;
            }

            NodoPedido aux = cabeza;
            while (aux.Siguiente != null)
            {
                if (aux.Siguiente.Dato.NumeroPedido == num)
                {
                    pila.GuardarAccion($"PEDIDO CANCELADO:#{aux.Siguiente.Dato.NumeroPedido}");

                    Console.WriteLine($"  ✔ Pedido #{num} cancelado.");

                    aux.Siguiente = aux.Siguiente.Siguiente;
                    return;
                }
                aux = aux.Siguiente;
            }
            Console.WriteLine("  ✘ Pedido no encontrado.");
        }

        public int ContarPedidos()
        {
            int cont = 0;
            NodoPedido aux = cabeza;
            while (aux != null) 
            { 
                cont++; 
                aux = aux.Siguiente; 
            }
            return cont;
        }
    }
}
