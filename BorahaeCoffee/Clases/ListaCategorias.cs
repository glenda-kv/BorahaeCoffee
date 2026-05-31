using System;
using BorahaeCoffee.Clases;

namespace BorahaeCoffee.Clases
{
    // ============================================================
    //  INTEGRANTE 4 - Ryan
    //  ESTRUCTURA: Lista Doblemente Circular
    //  MODULO: Categorías del Menú
    // ============================================================
    internal class ListaCategorias
    {
        NodoCategoria inicio = null;
        NodoCategoria fin = null;
        NodoCategoria actual = null;

        public void RegistrarCategoria(PilaAcciones pila)
        {
            Console.WriteLine("\n  ╔══════════════════════════════╗");
            Console.WriteLine("  ║     REGISTRAR CATEGORIA      ║");
            Console.WriteLine("  ╚══════════════════════════════╝");

            Categoria cat = new Categoria();

            Console.Write("  Nombre de la categoria: ");

            cat.Nombre = Console.ReadLine();
            Console.Write("  Descripcion: ");
            cat.Descripcion = Console.ReadLine();

            NodoCategoria nuevo = new NodoCategoria();
            nuevo.Dato = cat;

            if (inicio == null)
            {
                inicio = nuevo;
                fin = nuevo;
                nuevo.Siguiente = nuevo;
                nuevo.Anterior = nuevo;
                actual = inicio;
            }
            else
            {
                nuevo.Siguiente = inicio;
                nuevo.Anterior = fin;
                fin.Siguiente = nuevo;
                inicio.Anterior = nuevo;
                fin = nuevo;
            }

            pila.GuardarAccion($"CATEGORIA REGISTRADA:{cat.Nombre}");
            Console.WriteLine($"  ✔ Categoria '{cat.Nombre}' registrada.");
        }

        public void MostrarCategoriaActual()
        {

            Console.WriteLine("\n  ╔══════════════════════════════╗");
            Console.WriteLine("  ║     CATEGORIA ACTUAL         ║");
            Console.WriteLine("  ╚══════════════════════════════╝");

            if (actual == null)
            {
                Console.WriteLine("  ⚠  No hay categorias registradas.");
            }
            else
            {
                Console.WriteLine($"  ➜  {actual.Dato}");
            }
        }

        public void SiguienteCategoria()
        {
            if (actual == null) 
            { 
                Console.WriteLine("  ⚠  No hay categorias."); 
                return; 
            }
            actual = actual.Siguiente;
            Console.WriteLine($"  ➜  Categoria actual: {actual.Dato.Nombre}");
        }

        public void CategoriaAnterior()
        {
            if (actual == null) 
            { 
                Console.WriteLine("  ⚠  No hay categorias."); 
                return; 
            }

            actual = actual.Anterior;
            Console.WriteLine($"  ➜  Categoria actual: {actual.Dato.Nombre}");
        }

        public void MostrarTodasCategorias()
        {
            Console.WriteLine("\n  ╔══════════════════════════════════════╗");
            Console.WriteLine("  ║         TODAS LAS CATEGORIAS         ║");
            Console.WriteLine("  ╚══════════════════════════════════════╝");

            if (inicio == null) 
            { 
                Console.WriteLine("  ⚠  No hay categorias registradas."); 
                return; 
            }

            NodoCategoria aux = inicio;
            int i = 1;
            do
            {
                string marca = (aux == actual) ? " ◄ ACTUAL" : "";

                Console.WriteLine($"  {i}. {aux.Dato}{marca}");

                aux = aux.Siguiente;
                i++;
            } while (aux != inicio);
        }

        public void EliminarCategoriaActual()
        {
            Console.WriteLine("\n  ╔══════════════════════════════╗");
            Console.WriteLine("  ║      ELIMINAR CATEGORIA      ║");
            Console.WriteLine("  ╚══════════════════════════════╝");

            if (inicio == null) 
            { 
                Console.WriteLine("  ⚠  No hay categorias."); 
                return; 
            }

            Console.WriteLine($"  Eliminando: {actual.Dato.Nombre}");

            if (inicio == fin)
            {
                inicio = null; 
                fin = null; 
                actual = null;
                Console.WriteLine("  ✔ Categoria eliminada. Lista vacia.");
                return;
            }

            actual.Anterior.Siguiente = actual.Siguiente;
            actual.Siguiente.Anterior = actual.Anterior;

            if (actual == inicio)
            {
                inicio = actual.Siguiente;
            }
            if (actual == fin)
            {
                fin = actual.Anterior;
            }

            actual = inicio;
            Console.WriteLine("  ✔ Categoria eliminada.");
        }









        public string ObtenerNombreActual() 
        {
            return actual?.Dato?.Nombre ?? "";
        }
    }
}
