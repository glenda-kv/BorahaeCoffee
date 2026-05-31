using System;
using BorahaeCoffee.Clases;

namespace BorahaeCoffee.Clases
{
    // ============================================================
    //  INTEGRANTE 2 - Karol
    //  ESTRUCTURA: Pila (LIFO)
    //  MODULO: Función Deshacer
    // ============================================================
    internal class PilaAcciones
    {
        NodoAccion top = null;

        public void GuardarAccion(string accion)
        {
            NodoAccion nuevo = new NodoAccion();
            nuevo.Dato = accion;
            nuevo.Siguiente = top;
            top = nuevo;
        }

        public void DeshacerUltimaAccion()
        {
            Console.WriteLine("\n  ╔══════════════════════════════╗");
            Console.WriteLine("  ║      DESHACER ACCIÓN         ║");
            Console.WriteLine("  ╚══════════════════════════════╝");

            if (top == null)
            {
                Console.WriteLine("  ⚠  No hay acciones para deshacer.");
                return;
            }

            Console.WriteLine($"  ↩  Acción deshecha: {top.Dato}");
            top = top.Siguiente;
        }

        public void MostrarAcciones()
        {
            Console.WriteLine("\n  ╔══════════════════════════════════════╗");
            Console.WriteLine("  ║         ACCIONES RECIENTES           ║");
            Console.WriteLine("  ╚══════════════════════════════════════╝");

            if (top == null)
            {
                Console.WriteLine("  ⚠  No hay acciones registradas.");
                return;
            }

            NodoAccion aux = top;
            int i = 1;
            while (aux != null)
            {
                Console.WriteLine($"  {i}. {aux.Dato}");
                aux = aux.Siguiente;
                i++;
            }
        }
    }
}
