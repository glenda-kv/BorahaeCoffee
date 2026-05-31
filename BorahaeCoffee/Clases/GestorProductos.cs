using System;
using BorahaeCoffee.Clases;

namespace BorahaeCoffee.Clases
{
    // ============================================================
    //  INTEGRANTE 1 - Lucero
    //  ESTRUCTURA: Lista Enlazada Simple
    //  MODULO: Gestión de Productos del Menú
    // ============================================================
    internal class GestorProductos
    {
        NodoProducto cabeza = null;
        int contadorCodigo = 1;

        public int ContadorCodigo => contadorCodigo; 

        public void RegistrarProducto(PilaAcciones pila)
        {
            Console.WriteLine("\n  ╔══════════════════════════════╗");
            Console.WriteLine("  ║     REGISTRAR PRODUCTO       ║");
            Console.WriteLine("  ╚══════════════════════════════╝");

            Producto producto = new Producto();
            producto.Codigo = contadorCodigo++;

            Console.Write("  Nombre del producto : ");
            producto.Nombre = Console.ReadLine();

            Console.Write("  Precio (Bs): ");
            producto.Precio = double.Parse(Console.ReadLine());

            Console.Write("  Categoria: ");
            producto.Categoria = Console.ReadLine();

            Console.Write("  Disponible (s/n): ");
            producto.Disponible = Console.ReadLine().ToLower() == "s";

            NodoProducto nuevo = new NodoProducto();
            nuevo.Dato = producto;

            if (cabeza == null)
            {
                cabeza = nuevo;
            }
            else
            {
                NodoProducto aux = cabeza;
                while (aux.Siguiente != null)
                    aux = aux.Siguiente;
                aux.Siguiente = nuevo;
            }

            pila.GuardarAccion($"PRODUCTO AGREGADO:{producto.Codigo}");
            Console.WriteLine($"\n  ✔ Producto '{producto.Nombre}' registrado con codigo {producto.Codigo}");
        }

        public void MostrarProductos()
        {
            Console.WriteLine("\n  ╔══════════════════════════════════════════════════╗");
            Console.WriteLine("  ║              LISTA DE PRODUCTOS                  ║");
            Console.WriteLine("  ╚══════════════════════════════════════════════════╝");

            if (cabeza == null)
            {
                Console.WriteLine(" ⚠  No hay productos registrados.");
                return;
            }

            NodoProducto aux = cabeza;
            int i = 1;
            while (aux != null)
            {
                Console.WriteLine($"  {i}. {aux.Dato}");
                aux = aux.Siguiente;
                i++;
            }
        }

        public void BuscarProducto()
        {
            Console.WriteLine("\n  ╔══════════════════════════════╗");
            Console.WriteLine("  ║       BUSCAR PRODUCTO        ║");
            Console.WriteLine("  ╚══════════════════════════════╝");

            if (cabeza == null) 
            { 
                Console.WriteLine("  ⚠  No hay productos registrados."); 
                return; 
            }

            Console.Write("  Ingrese codigo o nombre : ");
            string busqueda = Console.ReadLine();

            NodoProducto aux = cabeza;
            bool encontrado = false;

            while (aux != null)
            {
                if (aux.Dato.Codigo.ToString() == busqueda ||
                    aux.Dato.Nombre.ToLower().Contains(busqueda.ToLower()))
                {
                    Console.WriteLine($"\n  ✔ {aux.Dato}");
                    encontrado = true;
                }
                aux = aux.Siguiente;
            }

            if (!encontrado)
                Console.WriteLine("  ✘ Producto no encontrado.");
        }

        public void ModificarProducto()
        {
            Console.WriteLine("\n  ╔══════════════════════════════╗");
            Console.WriteLine("  ║      MODIFICAR PRODUCTO      ║");
            Console.WriteLine("  ╚══════════════════════════════╝");

            if (cabeza == null) 
            { 
                Console.WriteLine("  ⚠  No hay productos registrados."); 
                return; 
            }

            Console.Write("  Ingrese el codigo del producto : ");
            int codigo = int.Parse(Console.ReadLine());

            NodoProducto aux = cabeza;
            while (aux != null)
            {
                if (aux.Dato.Codigo == codigo)
                {
                    Console.WriteLine($"  Producto actual: {aux.Dato}");

                    Console.Write("  Nuevo nombre (Enter para mantener) : ");
                    string nombre = Console.ReadLine();

                    if (!string.IsNullOrEmpty(nombre)) 
                    {
                        aux.Dato.Nombre = nombre;
                    }

                    Console.Write("  Nuevo precio (0 para mantener): ");
                    double precio = double.Parse(Console.ReadLine());

                    if (precio > 0)
                    {
                        aux.Dato.Precio = precio;
                    }

                    Console.Write("  Disponible (s/n): ");
                    aux.Dato.Disponible = Console.ReadLine().ToLower() == "s";

                    Console.WriteLine("  ✔ Producto modificado correctamente.");
                    return;
                }
                aux = aux.Siguiente;
            }
            Console.WriteLine("  ✘ Producto no encontrado.");
        }

        public void EliminarProducto(PilaAcciones pila)
        {
            Console.WriteLine("\n  ╔══════════════════════════════╗");
            Console.WriteLine("  ║      ELIMINAR PRODUCTO       ║");
            Console.WriteLine("  ╚══════════════════════════════╝");

            if (cabeza == null) 
            { 
                Console.WriteLine("  ⚠  No hay productos registrados."); 
                return; 
            }

            Console.Write("  Ingrese el codigo del producto : ");
            int codigo = int.Parse(Console.ReadLine());

            if (cabeza.Dato.Codigo == codigo)
            {
                pila.GuardarAccion($"PRODUCTO ELIMINADO:{cabeza.Dato.Nombre}");
                Console.WriteLine($"  ✔ '{cabeza.Dato.Nombre}' eliminado.");
                cabeza = cabeza.Siguiente;
                return;
            }

            NodoProducto aux = cabeza;
            while (aux.Siguiente != null)
            {
                if (aux.Siguiente.Dato.Codigo == codigo)
                {
                    pila.GuardarAccion($"PRODUCTO ELIMINADO:{aux.Siguiente.Dato.Nombre}");
                    Console.WriteLine($"  ✔ '{aux.Siguiente.Dato.Nombre}' eliminado.");
                    aux.Siguiente = aux.Siguiente.Siguiente;
                    return;
                }
                aux = aux.Siguiente;
            }
            Console.WriteLine("  ✘ Producto no encontrado.");
        }

        public void VerDisponibles()
        {
            Console.WriteLine("\n  ╔══════════════════════════════════════╗");
            Console.WriteLine("  ║         PRODUCTOS DISPONIBLES        ║");
            Console.WriteLine("  ╚══════════════════════════════════════╝");

            NodoProducto aux = cabeza;
            bool disp = false;
            while (aux != null)
            {
                if (aux.Dato.Disponible)
                {
                    Console.WriteLine($"  ✔ {aux.Dato}");
                    disp = true;
                }
                aux = aux.Siguiente;
            }
            if (!disp) 
            {
                Console.WriteLine("  ⚠  No hay productos disponibles.");
            }
        }

        public int ContarProductos()
        {
            int contador = 0;
            NodoProducto aux = cabeza;
            while (aux != null) 
            { 
                contador++; 
                aux = aux.Siguiente; 
            }
            return contador;
        }

        public Producto BuscarPorCodigo(int codigo)
        {
            NodoProducto aux = cabeza;
            while (aux != null)
            {
                if (aux.Dato.Codigo == codigo) 
                {
                    return aux.Dato;
                }
                aux = aux.Siguiente;
            }
            return null;
        }
    }
}
