using System;
using BorahaeCoffee.Clases;

namespace BorahaeCoffee.Clases
{
    //  3 - Mihael
    //  ESTRUCTURA: Cola Circular
    internal class ColaCircularPedidos
    {
        NodoPedido frente = null;
        NodoPedido fin = null;

        public void AgregarPedidoPreparacion(Pedido pedido)
        {
            NodoPedido nuevo = new NodoPedido();
            nuevo.Dato = pedido;
            nuevo.Dato.Estado = "En Preparacion";

            if (frente == null)
            {
                frente = nuevo;
                fin = nuevo;
                fin.Siguiente = frente;
            }
            else
            {
                fin.Siguiente = nuevo;
                fin = nuevo;
                fin.Siguiente = frente;
            }

            Console.WriteLine($"  ✔ Pedido #{pedido.NumeroPedido} enviado a preparacion.");
        }

        public void MostrarPendientes()
        {
            Console.WriteLine("\n  ╔══════════════════════════════════════════════════╗");
            Console.WriteLine("  ║           PEDIDOS EN PREPARACIÓN                 ║");
            Console.WriteLine("  ╚══════════════════════════════════════════════════╝");

            if (frente == null)
            {
                Console.WriteLine("  ⚠  No hay pedidos en preparacion.");
                return;
            }

            NodoPedido aux = frente;
            int i = 1;
            do
            {
                Console.WriteLine($"  {i}. {aux.Dato}");
                aux = aux.Siguiente;
                i++;

            } while (aux != frente);
        }

        public void VerProximoPedido()
        {
            Console.WriteLine("\n  ╔══════════════════════════════╗");
            Console.WriteLine("  ║     PRÓXIMO A PREPARAR       ║");
            Console.WriteLine("  ╚══════════════════════════════╝");

            if (frente == null)
            {
                Console.WriteLine("  ⚠  No hay pedidos en preparacion.");
            }
            else
            {
                Console.WriteLine($"  ➜  {frente.Dato}");
            }
        }

        public Pedido MarcarComoListo()
        {
            Console.WriteLine("\n  ╔══════════════════════════════╗");
            Console.WriteLine("  ║     MARCAR PEDIDO LISTO      ║");
            Console.WriteLine("  ╚══════════════════════════════╝");

            if (frente == null)
            {
                Console.WriteLine("  ⚠  No hay pedidos en preparacion.");
                return null;
            }

            frente.Dato.Estado = "Listo";
            Console.WriteLine($"  ✔ Pedido #{frente.Dato.NumeroPedido} marcado como LISTO.");
            return frente.Dato;

        }


        public void EntregarPedido()
        {
            Console.WriteLine("\n  ╔══════════════════════════════╗");
            Console.WriteLine("  ║      ENTREGAR PEDIDO         ║");
            Console.WriteLine("  ╚══════════════════════════════╝");

            if (frente == null)
            {
                Console.WriteLine("  ⚠  No hay pedidos en preparacion.");
                return;
            }

            Console.WriteLine($"  ✔ Pedido #{frente.Dato.NumeroPedido} entregado a {frente.Dato.NombreCliente}.");

            if (frente == fin)
            {
                frente = null;
                fin = null;
            }
            else
            {
                frente = frente.Siguiente;
                fin.Siguiente = frente;
            }
        }

        public bool CancelarPedidoPreparacion(int numpedido)
        {
            if (frente == null)
            {
                return false;
            }

            if (frente == fin && frente.Dato.NumeroPedido == numpedido)
            {
                frente = null;
                fin = null;
                return true;
            }

            if (frente.Dato.NumeroPedido == numpedido)
            {
                frente = frente.Siguiente;
                fin.Siguiente = frente;
                return true;
            }

            NodoPedido aux = frente;

            while (aux.Siguiente != frente)
            {
                if (aux.Siguiente.Dato.NumeroPedido == numpedido)
                {
                    if (aux.Siguiente == fin)
                    {
                        fin = aux;
                    }

                    aux.Siguiente = aux.Siguiente.Siguiente;
                    fin.Siguiente = frente;

                    return true;
                }

                aux = aux.Siguiente;
            }

            return false;
        }

        public bool EstaVacia()
        {
            return frente == null;
        }

        public int ContarPedidos()
        {
            if (EstaVacia())
            {
                return 0;
            }
            
            int contador = 0;
            NodoPedido aux = frente;
            do
            {
                contador++;
                aux = aux.Siguiente;

            } while (aux != frente);

            return contador;
        }
    }
}
