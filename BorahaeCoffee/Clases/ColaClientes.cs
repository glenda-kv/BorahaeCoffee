using System;
using BorahaeCoffee.Clases;

namespace BorahaeCoffee.Clases
{
    // ============================================================
    //  INTEGRANTE 2 - Karol
    //  ESTRUCTURA: Cola (FIFO)
    //  MODULO: Gestión de Clientes en Espera
    // ============================================================
    internal class ColaClientes
    {
        NodoCliente frente = null;
        NodoCliente fin = null;

        int contarcliente = 1;
        int atendidos = 0;

        public int TotalAtendidos => atendidos;

        public void RegistrarCliente(PilaAcciones pila)
        {
            Console.WriteLine("\n  ╔══════════════════════════════╗");
            Console.WriteLine("  ║     REGISTRAR CLIENTE        ║");
            Console.WriteLine("  ╚══════════════════════════════╝");

            Cliente cliente = new Cliente();
            cliente.Numero = contarcliente++;

            Console.Write("  Nombre del cliente: ");
            cliente.Nombre = Console.ReadLine();

            Console.Write("  Telefono: ");
            cliente.Telefono = Console.ReadLine();

            NodoCliente nuevo = new NodoCliente();
            nuevo.Dato = cliente;

            if (frente == null)
            {
                frente = nuevo;
                fin = nuevo;
            }
            else
            {
                fin.Siguiente = nuevo;
                fin = nuevo;
            }

            pila.GuardarAccion($"CLIENTE REGISTRADO:{cliente.Nombre}");
            Console.WriteLine($"\n  ✔ {cliente.Nombre} agregado a la fila (Turno #{cliente.Numero})");
        }

        public void AtenderCliente()
        {
            Console.WriteLine("\n  ╔══════════════════════════════╗");
            Console.WriteLine("  ║      ATENDER CLIENTE         ║");
            Console.WriteLine("  ╚══════════════════════════════╝");

            if (frente == null)
            {
                Console.WriteLine("  ⚠  No hay clientes en espera.");
                return;
            }

            Console.WriteLine($"  ✔ Atendiendo a: {frente.Dato}");
            frente = frente.Siguiente;
            if (frente == null) 
            {
                fin = null;
            }
            atendidos++;
        }

        public void MostrarClientes()
        {
            Console.WriteLine("\n  ╔══════════════════════════════════════╗");
            Console.WriteLine("  ║        CLIENTES EN ESPERA            ║");
            Console.WriteLine("  ╚══════════════════════════════════════╝");

            if (frente == null)
            {
                Console.WriteLine("  ⚠  No hay clientes en espera.");
                return;
            }

            NodoCliente aux = frente;
            int pos = 1;
            while (aux != null)
            {
                Console.WriteLine($"  {pos}. {aux.Dato}");
                aux = aux.Siguiente;
                pos++;
            }
        }

        public void VerProximoCliente()
        {
            Console.WriteLine("\n  ╔══════════════════════════════╗");
            Console.WriteLine("  ║      PRÓXIMO CLIENTE         ║");
            Console.WriteLine("  ╚══════════════════════════════╝");

            if (frente == null)
            {
                Console.WriteLine("  ⚠  No hay clientes en espera.");
            }
            else
            {
                Console.WriteLine($"  ➜  {frente.Dato}");
            }
        }

        public void ContarClientes()
        {
            int contador = 0;
            NodoCliente aux = frente;
            while (aux != null) 
            { 
                contador++; 
                aux = aux.Siguiente; 
            }
            Console.WriteLine($"\n  ➜  Clientes en espera: {contador}");
        }

        public int ObtenerCantidad()
        {
            int contador = 0;
            NodoCliente aux = frente;
            while (aux != null) 
            { 
                contador++; 
                aux = aux.Siguiente; 
            }
            return contador;
        }
    }
}
