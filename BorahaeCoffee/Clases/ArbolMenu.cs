using System;
using BorahaeCoffee.Clases;

namespace BorahaeCoffee.Clases
{
    // ============================================================
    //  INTEGRANTE 4 - Ryan
    //  ESTRUCTURA: Árbol (hijo-izquierdo / hermano-derecho)
    //  MODULO: Menú Jerárquico
    // ============================================================
    internal class ArbolMenu
    {
        NodoArbol raiz = null;

        public ArbolMenu()
        {
            raiz = new NodoArbol();
            raiz.Nombre = "☕ BORAHAE COFFEE - MENU";
            raiz.EsCategoria = false;
        }

        public void AgregarCategoria()
        {
            Console.WriteLine("\n  ╔══════════════════════════════╗");
            Console.WriteLine("  ║    AGREGAR CATEGORIA         ║");
            Console.WriteLine("  ╚══════════════════════════════╝");

            Console.Write("  Nombre de la categoria : ");
            string nombre = Console.ReadLine();

            NodoArbol nueva = new NodoArbol();
            nueva.Nombre = nombre;
            nueva.EsCategoria = true;

            if (raiz.HijoIzquierdo == null)
            {
                raiz.HijoIzquierdo = nueva;
            }
            else
            {
                NodoArbol aux = raiz.HijoIzquierdo;
                while (aux.HermanoDerecho != null)
                {
                    aux = aux.HermanoDerecho;
                }
                aux.HermanoDerecho = nueva;
            }

            Console.WriteLine($"  ✔ Categoria '{nombre}' agregada al menu.");
        }

        public void AgregarProducto()
        {
            Console.WriteLine("\n  ╔══════════════════════════════╗");
            Console.WriteLine("  ║    AGREGAR PRODUCTO          ║");
            Console.WriteLine("  ╚══════════════════════════════╝");

            if (raiz.HijoIzquierdo == null)
            {
                Console.WriteLine("  ⚠  No hay categorias en el menu. Agregue una primero.");
                return;
            }

            Console.WriteLine("  Categorias disponibles:");

            NodoArbol cat = raiz.HijoIzquierdo;
            int i = 1;

            while (cat != null)
            {
                Console.WriteLine($"  {i}. {cat.Nombre}");
                cat = cat.HermanoDerecho;
                i++;
            }

            Console.Write("  Seleccione categoria (numero) : ");
            int seleccion = int.Parse(Console.ReadLine());

            cat = raiz.HijoIzquierdo;

            for (int j = 1; j < seleccion && cat != null; j++)
            {
                cat = cat.HermanoDerecho;
            }

            if (cat == null) 
            {
                Console.WriteLine("  ✘ Categoria no valida."); 
                return; 
            }

            Console.Write("  Nombre del producto: ");
            string nombreProd = Console.ReadLine();

            NodoArbol producto = new NodoArbol();

            producto.Nombre = nombreProd;

            producto.EsCategoria = false;

            if (cat.HijoIzquierdo == null)
            {
                cat.HijoIzquierdo = producto;
            }
            else
            {
                NodoArbol aux = cat.HijoIzquierdo;
                while (aux.HermanoDerecho != null)
                {
                    aux = aux.HermanoDerecho;
                }
                aux.HermanoDerecho = producto;
            }

            Console.WriteLine($"  ✔ '{nombreProd}' agregado a '{cat.Nombre}'.");
        }

        public void MostrarMenuCompleto()
        {
            Console.WriteLine("\n  ╔══════════════════════════════════════════════════╗");
            Console.WriteLine("  ║              MENÚ COMPLETO                       ║");
            Console.WriteLine("  ╚══════════════════════════════════════════════════╝");
            Console.WriteLine($"\n  {raiz.Nombre}");
            MostrarNodo(raiz.HijoIzquierdo, 1); 
        }

        private void MostrarNodo(NodoArbol nodo, int nivel)
        {
            if (nodo == null)
            {
                return;
            }

            string sangria = new string(' ', nivel * 4);

            string icono = nodo.EsCategoria ? "📂" : "  •";

            Console.WriteLine($"  {sangria}{icono} {nodo.Nombre}");

            MostrarNodo(nodo.HijoIzquierdo, nivel + 1);
            MostrarNodo(nodo.HermanoDerecho, nivel);
        }

        public void BuscarPorCategoria()
        {
            Console.WriteLine("\n  ╔══════════════════════════════╗");
            Console.WriteLine("  ║    BUSCAR POR CATEGORIA      ║");
            Console.WriteLine("  ╚══════════════════════════════╝");

            if (raiz.HijoIzquierdo == null) 
            { 
                Console.WriteLine("  ⚠  No hay categorias."); 
                return; 
            }

            Console.Write("  Nombre de la categoria : ");
            string busqueda = Console.ReadLine();

            NodoArbol cat = raiz.HijoIzquierdo;

            while (cat != null)
            {
                if (cat.Nombre.ToLower().Contains(busqueda.ToLower()))
                {
                    Console.WriteLine($"\n  📂 {cat.Nombre}:");

                    NodoArbol prod = cat.HijoIzquierdo;

                    if (prod == null)
                    {
                        Console.WriteLine("     (sin productos)");
                    }
                    while (prod != null)
                    {
                        Console.WriteLine($"     • {prod.Nombre}");
                        prod = prod.HermanoDerecho;
                    }
                    return;
                }
                cat = cat.HermanoDerecho;
            }
            Console.WriteLine("  ✘ Categoria no encontrada.");
        }
    }
}
