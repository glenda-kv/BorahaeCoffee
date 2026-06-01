using System;
using BorahaeCoffee.Clases;

namespace BorahaeCoffee.Clases
{
    //  4 - Ryan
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

            if (raiz.NIzquierdo == null)
            {
                raiz.NIzquierdo = nueva;
            }
            else
            {
                NodoArbol aux = raiz.NIzquierdo;
                while (aux.NDerecho != null)
                {
                    aux = aux.NDerecho;
                }
                aux.NDerecho = nueva;
            }

            Console.WriteLine($"  ✔ Categoria '{nombre}' agregada al menu.");
        }

        public void AgregarProducto()
        {
            Console.WriteLine("\n  ╔══════════════════════════════╗");
            Console.WriteLine("  ║    AGREGAR PRODUCTO          ║");
            Console.WriteLine("  ╚══════════════════════════════╝");

            if (raiz.NIzquierdo == null)
            {
                Console.WriteLine("  ⚠  No hay categorias en el menu. Agregue una primero.");
                return;
            }

            Console.WriteLine("  Categorias disponibles:");

            NodoArbol cat = raiz.NIzquierdo;
            int i = 1;

            while (cat != null)
            {
                Console.WriteLine($"  {i}. {cat.Nombre}");
                cat = cat.NDerecho;
                i++;
            }

            Console.Write("  Seleccione categoria (numero) : ");
            int seleccion = int.Parse(Console.ReadLine());

            cat = raiz.NIzquierdo;

            for (int j = 1; j < seleccion && cat != null; j++)
            {
                cat = cat.NDerecho;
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

            if (cat.NIzquierdo == null)
            {
                cat.NIzquierdo = producto;
            }
            else
            {
                NodoArbol aux = cat.NIzquierdo;
                while (aux.NDerecho != null)
                {
                    aux = aux.NDerecho;
                }
                aux.NDerecho = producto;
            }

            Console.WriteLine($"  ✔ '{nombreProd}' agregado a '{cat.Nombre}'.");
        }

        public void MostrarMenuCompleto()
        {
            Console.WriteLine("\n  ╔══════════════════════════════════════════════════╗");
            Console.WriteLine("  ║              MENÚ COMPLETO                       ║");
            Console.WriteLine("  ╚══════════════════════════════════════════════════╝");
            Console.WriteLine($"\n  {raiz.Nombre}");
            MostrarNodo(raiz.NIzquierdo, 1); 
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

            MostrarNodo(nodo.NIzquierdo, nivel + 1);
            MostrarNodo(nodo.NDerecho, nivel);
        }

        public void BuscarPorCategoria()
        {
            Console.WriteLine("\n  ╔══════════════════════════════╗");
            Console.WriteLine("  ║    BUSCAR POR CATEGORIA      ║");
            Console.WriteLine("  ╚══════════════════════════════╝");

            if (raiz.NIzquierdo == null) 
            { 
                Console.WriteLine("  ⚠  No hay categorias."); 
                return; 
            }

            Console.Write("  Nombre de la categoria : ");
            string busqueda = Console.ReadLine();

            NodoArbol cat = raiz.NIzquierdo;

            while (cat != null)
            {
                if (cat.Nombre.ToLower().Contains(busqueda.ToLower()))
                {
                    Console.WriteLine($"\n  📂 {cat.Nombre}:");

                    NodoArbol prod = cat.NIzquierdo;

                    if (prod == null)
                    {
                        Console.WriteLine("     (sin productos)");
                    }
                    while (prod != null)
                    {
                        Console.WriteLine($"     • {prod.Nombre}");
                        prod = prod.NDerecho;
                    }
                    return;
                }
                cat = cat.NDerecho;
            }
            Console.WriteLine("  ✘ Categoria no encontrada.");
        }

        string VarificarTexto(string cad)
        {
            while(!string.IsNullOrWhiteSpace(cad))
            {
                Console.WriteLine("Error capa 8");
                cad = Console.ReadLine();
            }
            return cad;
        }

        int VarificarNumero(string cad)
        {
            int num;
            while (int.TryParse(cad, out num))
            {
                Console.WriteLine("Error capa 8");
                cad = Console.ReadLine();
            }
            return num;
        }
    }
}
