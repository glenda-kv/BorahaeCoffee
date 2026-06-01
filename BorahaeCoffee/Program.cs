using System;
using BorahaeCoffee.Clases;

namespace BorahaeCoffee
{
    internal class Program
    {
        static PilaAcciones pila = new PilaAcciones();
        static GestorProductos productos = new GestorProductos();
        static ColaClientes clientes = new ColaClientes();
        static GestorPedidos pedidos = new GestorPedidos();
        static ColaCircularPedidos preparacion = new ColaCircularPedidos();
        static HistorialVentas historial = new HistorialVentas();
        static ListaCategorias categorias = new ListaCategorias();
        static ArbolMenu arbol = new ArbolMenu();
        static Reportes reportes = new Reportes();


        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            MostrarBienvenida();
            int opcion;
            do
            {
                MostrarMenuPrincipal();
                Console.Write("  Seleccione una opcion: ");
                opcion = int.Parse(Console.ReadLine());
                switch (opcion)
                {
                    case 1: 
                        MenuProductos();   
                        break;
                    case 2: 
                        MenuClientes();    
                        break;
                    case 3: 
                        MenuPedidos();     
                        break;
                    case 4: 
                        MenuPreparacion(); 
                        break;
                    case 5: 
                        MenuHistorial();   
                        break;
                    case 6: 
                        MenuDeshacer();    
                        break;
                    case 7: 
                        MenuCategorias();  
                        break;
                    case 8: 
                        MenuArbol();       
                        break;
                    case 9: 
                        reportes.MostrarReporte(productos, clientes, pedidos, preparacion, historial); 
                        break;
                    case 0: 
                        MostrarDespedida(); 
                        break;
                    default: 
                        Console.WriteLine("\n  X Opcion invalida."); 
                        break;
                }
            } while (opcion != 0);
        }



        static void MostrarBienvenida()
        {
            Console.Clear();
            Console.WriteLine();
            Console.WriteLine();
            Console.WriteLine("  ╔══════════════════════════════════════════════════════════════════════╗");
            Console.WriteLine("  ║                                                                      ║");
            Console.WriteLine("  ║      ██████╗  ██████╗ ██████╗  █████╗ ██╗  ██╗ █████╗ ███████╗       ║");
            Console.WriteLine("  ║      ██╔══██╗██╔═══██╗██╔══██╗██╔══██╗██║  ██║██╔══██╗██╔════╝       ║");
            Console.WriteLine("  ║      ██████╔╝██║   ██║██████╔╝███████║███████║███████║█████╗         ║");
            Console.WriteLine("  ║      ██╔══██╗██║   ██║██╔══██╗██╔══██║██╔══██║██╔══██║██╔══╝         ║");
            Console.WriteLine("  ║      ██████╔╝╚██████╔╝██║  ██║██║  ██║██║  ██║██║  ██║███████╗       ║");
            Console.WriteLine("  ║      ╚═════╝  ╚═════╝ ╚═╝  ╚═╝╚═╝  ╚═╝╚═╝  ╚═╝╚═╝  ╚═╝╚══════╝       ║");
            Console.WriteLine("  ║                                                                      ║");
            Console.WriteLine("  ║                         ☕  C O F F E E  ☕                          ║");
            Console.WriteLine("  ║                                                                      ║");
            Console.WriteLine("  ╚══════════════════════════════════════════════════════════════════════╝");
            Console.WriteLine();
            Console.Write("  Presione Enter para continuar...");
            Console.ReadLine();
        }

        static void MostrarDespedida()
        {
            Console.Clear();
            Console.WriteLine();
            Console.WriteLine("  ╔══════════════════════════════════════════════════════╗");
            Console.WriteLine("  ║                                                      ║");
            Console.WriteLine("  ║     ¡Gracias por usar BORAHAE COFFEE! ☕            ║");
            Console.WriteLine("  ║                                                      ║");
            Console.WriteLine("  ║           Hasta la próxima taza...                   ║");
            Console.WriteLine("  ║                                                      ║");
            Console.WriteLine("  ╚══════════════════════════════════════════════════════╝");
            Console.WriteLine();
        }

        static void MostrarMenuPrincipal()
        {
            Console.Clear();
            Console.WriteLine();
            Console.WriteLine("  ╔══════════════════════════════════════════════════════╗");
            Console.WriteLine("  ║           ☕  BORAHAE COFFEE  ☕                     ║");
            Console.WriteLine("  ║         Sistema de Gestión de Cafetería              ║");
            Console.WriteLine("  ╠══════════════════════════════════════════════════════╣");
            Console.WriteLine("  ║                                                      ║");
            Console.WriteLine("  ║   1.  🛒  Gestión de Productos                       ║");
            Console.WriteLine("  ║   2.  👥  Gestión de Clientes                        ║");
            Console.WriteLine("  ║   3.  📋  Registro de Pedidos                        ║");
            Console.WriteLine("  ║   4.  🍳  Pedidos en Preparación                     ║");
            Console.WriteLine("  ║   5.  📜  Historial de Ventas                        ║");
            Console.WriteLine("  ║   6.  ↩️   Deshacer Última Acción                    ║");
            Console.WriteLine("  ║   7.  🗂️   Categorías del Menú                       ║");
            Console.WriteLine("  ║   8.  🌳  Menú Jerárquico                            ║");
            Console.WriteLine("  ║   9.  📊  Reportes del Sistema                       ║");
            Console.WriteLine("  ║   0.  🚪  Salir                                      ║");
            Console.WriteLine("  ║                                                      ║");
            Console.WriteLine("  ╚══════════════════════════════════════════════════════╝");
        }

        static void MenuProductos()
        {
            int op;
            do
            {
                Console.Clear();
                Console.WriteLine("\n  ╔══════════════════════════════════════╗");
                Console.WriteLine("  ║       🛒  GESTIÓN DE PRODUCTOS       ║");
                Console.WriteLine("  ╠══════════════════════════════════════╣");
                Console.WriteLine("  ║  1. Registrar producto               ║");
                Console.WriteLine("  ║  2. Mostrar todos los productos      ║");
                Console.WriteLine("  ║  3. Buscar producto                  ║");
                Console.WriteLine("  ║  4. Modificar producto               ║");
                Console.WriteLine("  ║  5. Eliminar producto                ║");
                Console.WriteLine("  ║  6. Ver productos disponibles        ║");
                Console.WriteLine("  ║  0. Volver                           ║");
                Console.WriteLine("  ╚══════════════════════════════════════╝");
                Console.Write("  Opcion: ");
                op = int.Parse(Console.ReadLine());

                switch (op)
                {
                    case 1: 
                        productos.RegistrarProducto(pila); 
                        break;
                    case 2: 
                        productos.MostrarProductos(); 
                        break;
                    case 3: 
                        productos.BuscarProducto(); 
                        break;
                    case 4: 
                        productos.ModificarProducto(); 
                        break;
                    case 5: 
                        productos.EliminarProducto(pila); 
                        break;
                    case 6: 
                        productos.VerDisponibles(); 
                        break;
                    case 0: 
                        break;
                    default: 
                        Console.WriteLine("  ✘ Opcion invalida."); 
                        break;
                }
                if (op != 0) Pausar();
            } while (op != 0);
        }

        static void MenuClientes()
        {
            int op;
            do
            {
                Console.Clear();
                Console.WriteLine("\n  ╔══════════════════════════════════════╗");
                Console.WriteLine("  ║       👥  GESTIÓN DE CLIENTES        ║");
                Console.WriteLine("  ╠══════════════════════════════════════╣");
                Console.WriteLine("  ║  1. Registrar cliente en fila        ║");
                Console.WriteLine("  ║  2. Mostrar clientes en espera       ║");
                Console.WriteLine("  ║  3. Atender siguiente cliente        ║");
                Console.WriteLine("  ║  4. Ver proximo cliente              ║");
                Console.WriteLine("  ║  5. Contar clientes en espera        ║");
                Console.WriteLine("  ║  0. Volver                           ║");
                Console.WriteLine("  ╚══════════════════════════════════════╝");
                Console.Write("  Opcion: ");
                op = int.Parse(Console.ReadLine());

                switch (op)
                {
                    case 1: 
                        clientes.RegistrarCliente(pila); 
                        break;
                    case 2: 
                        clientes.MostrarClientes();      
                        break;
                    case 3: 
                        clientes.AtenderCliente();       
                        break;
                    case 4: 
                        clientes.VerProximoCliente();    
                        break;
                    case 5: 
                        clientes.ContarClientes();       
                        break;
                    case 0: 
                        break;
                    default: 
                        Console.WriteLine("  X Opcion invalida.");
                        break;
                }
                if (op != 0) Pausar();
            } while (op != 0);
        }

        static void MenuPedidos()
        {
            int op;
            do
            {
                Console.Clear();
                Console.WriteLine("\n  ╔══════════════════════════════════════╗");
                Console.WriteLine("  ║       📋  REGISTRO DE PEDIDOS        ║");
                Console.WriteLine("  ╠══════════════════════════════════════╣");
                Console.WriteLine("  ║  1. Crear nuevo pedido               ║");
                Console.WriteLine("  ║  2. Mostrar pedidos registrados      ║");
                Console.WriteLine("  ║  3. Cancelar pedido                  ║");
                Console.WriteLine("  ║  0. Volver                           ║");
                Console.WriteLine("  ╚══════════════════════════════════════╝");
                Console.Write("  Opcion: ");
                op = int.Parse(Console.ReadLine());

                switch (op)
                {
                    case 1: 
                        pedidos.CrearPedido(pila, preparacion, historial); 
                        break;
                    case 2: 
                        pedidos.MostrarPedidos();                       
                        break;
                    case 3: 
                        pedidos.CancelarPedido(pila, preparacion);                   
                        break;
                    case 0: 
                        break;
                    default: 
                        Console.WriteLine("  X Opcion invalida."); 
                        break;
                }
                if (op != 0) Pausar();
            } while (op != 0);
        }

        static void MenuPreparacion()
        {
            int op;
            do
            {
                Console.Clear();
                Console.WriteLine("\n  ╔══════════════════════════════════════╗");
                Console.WriteLine("  ║     🍳  PEDIDOS EN PREPARACIÓN       ║");
                Console.WriteLine("  ╠══════════════════════════════════════╣");
                Console.WriteLine("  ║  1. Ver pedidos pendientes           ║");
                Console.WriteLine("  ║  2. Ver proximo pedido               ║");
                Console.WriteLine("  ║  3. Marcar pedido como listo         ║");
                Console.WriteLine("  ║  4. Entregar pedido (registrar venta)║");
                Console.WriteLine("  ║  0. Volver                           ║");
                Console.WriteLine("  ╚══════════════════════════════════════╝");
                Console.Write("  Opcion: ");
                op = int.Parse(Console.ReadLine());

                switch (op)
                {
                    case 1: 
                        preparacion.MostrarPendientes(); 
                        break;
                    case 2: 
                        preparacion.VerProximoPedido();  
                        break;
                    case 3: 
                        preparacion.MarcarComoListo();   
                        break;
                    case 4:
                        if (!preparacion.EstaVacia())
                        {
                            Pedido pedidoListo = preparacion.MarcarComoListo();
                            if (pedidoListo != null)
                            {
                                historial.RegistrarVenta(pedidoListo);
                                preparacion.EntregarPedido();
                            }
                        }
                        else
                        {
                            Console.WriteLine("  No hay pedidos en preparacion.");
                        }
                        break;

                    case 0: 
                        break;

                    default: 
                        Console.WriteLine("  X Opcion invalida."); 
                        break;
                }
                if (op != 0) Pausar();
            } while (op != 0);
        }

        static void MenuHistorial()
        {
            int op;
            do
            {
                Console.Clear();
                Console.WriteLine("\n  ╔══════════════════════════════════════╗");
                Console.WriteLine("  ║       📜  HISTORIAL DE VENTAS        ║");
                Console.WriteLine("  ╠══════════════════════════════════════╣");
                Console.WriteLine("  ║  1. Ver historial (adelante)         ║");
                Console.WriteLine("  ║  2. Ver historial (atras)            ║");
                Console.WriteLine("  ║  3. Buscar venta por numero          ║");
                Console.WriteLine("  ║  4. Total vendido                    ║");
                Console.WriteLine("  ║  5. Cantidad de ventas               ║");
                Console.WriteLine("  ║  0. Volver                           ║");
                Console.WriteLine("  ╚══════════════════════════════════════╝");
                Console.Write("  Opcion: ");
                op = int.Parse(Console.ReadLine());

                switch (op)
                {
                    case 1: 
                        historial.MostrarHistorialAdelante(); 
                        break;
                    case 2: 
                        historial.MostrarHistorialAtras(); 
                        break;
                    case 3: 
                        historial.BuscarVenta(); 
                        break;
                    case 4: 
                        Console.WriteLine("\n  Total vendido: Bs " + historial.TotalVendido().ToString("F2")); 
                        break;
                    case 5: 
                        Console.WriteLine("\n  Ventas finalizadas: " + historial.CantidadVentas()); 
                        break;
                    case 0: 
                        break;
                    default: 
                        Console.WriteLine("  X Opcion invalida."); 
                        break;
                }
                if (op != 0) Pausar();
            } while (op != 0);
        }

        static void MenuDeshacer()
        {
            int op;
            do
            {
                Console.Clear();
                Console.WriteLine("\n  ╔══════════════════════════════════════╗");
                Console.WriteLine("  ║       ↩️   FUNCIÓN DESHACER            ║");
                Console.WriteLine("  ╠══════════════════════════════════════╣");
                Console.WriteLine("  ║  1. Deshacer ultima accion           ║");
                Console.WriteLine("  ║  2. Ver acciones recientes           ║");
                Console.WriteLine("  ║  0. Volver                           ║");
                Console.WriteLine("  ╚══════════════════════════════════════╝");
                Console.Write("  Opcion: ");
                op = int.Parse(Console.ReadLine());

                switch (op)
                {
                    case 1: 
                        pila.DeshacerUltimaAccion(); 
                        break;
                    case 2: 
                        pila.MostrarAcciones();      
                        break;
                    case 0: 
                        break;
                    default: 
                        Console.WriteLine("  X Opcion invalida."); 
                        break;
                }
                if (op != 0) Pausar();
            } while (op != 0);
        }

        static void MenuCategorias()
        {
            int op;
            do
            {
                Console.Clear();
                Console.WriteLine("\n  ╔══════════════════════════════════════╗");
                Console.WriteLine("  ║       🗂️   CATEGORÍAS DEL MENÚ         ║");
                Console.WriteLine("  ╠══════════════════════════════════════╣");
                Console.WriteLine("  ║  1. Registrar categoria              ║");
                Console.WriteLine("  ║  2. Ver categoria actual             ║");
                Console.WriteLine("  ║  3. Siguiente categoria              ║");
                Console.WriteLine("  ║  4. Categoria anterior               ║");
                Console.WriteLine("  ║  5. Mostrar todas las categorias     ║");
                Console.WriteLine("  ║  6. Eliminar categoria actual        ║");
                Console.WriteLine("  ║  0. Volver                           ║");
                Console.WriteLine("  ╚══════════════════════════════════════╝");
                Console.Write("  Opcion: ");
                op = int.Parse(Console.ReadLine());

                switch (op)
                {
                    case 1: 
                        categorias.RegistrarCategoria(pila);  
                        break;
                    case 2: 
                        categorias.MostrarCategoriaActual();  
                        break;
                    case 3: 
                        categorias.SiguienteCategoria();      
                        break;
                    case 4: 
                        categorias.CategoriaAnterior();       
                        break;
                    case 5: 
                        categorias.MostrarTodasCategorias();  
                        break;
                    case 6: 
                        categorias.EliminarCategoriaActual(); 
                        break;
                    case 0: 
                        break;
                    default: 
                        Console.WriteLine("  X Opcion invalida."); 
                        break;
                }
                if (op != 0) Pausar();
            } while (op != 0);
        }

        static void MenuArbol()
        {
            int op;
            do
            {
                Console.Clear();
                Console.WriteLine("\n  ╔══════════════════════════════════════╗");
                Console.WriteLine("  ║       🌳  MENÚ JERÁRQUICO            ║");
                Console.WriteLine("  ╠══════════════════════════════════════╣");
                Console.WriteLine("  ║  1. Agregar categoria al arbol       ║");
                Console.WriteLine("  ║  2. Agregar producto a categoria     ║");
                Console.WriteLine("  ║  3. Mostrar menu completo            ║");
                Console.WriteLine("  ║  4. Buscar productos por categoria   ║");
                Console.WriteLine("  ║  0. Volver                           ║");
                Console.WriteLine("  ╚══════════════════════════════════════╝");
                Console.Write("  Opcion: ");
                op = int.Parse(Console.ReadLine());

                switch (op)
                {
                    case 1: 
                        arbol.AgregarCategoria();    
                        break;
                    case 2: 
                        arbol.AgregarProducto();     
                        break;
                    case 3: 
                        arbol.MostrarMenuCompleto(); 
                        break;
                    case 4: 
                        arbol.BuscarPorCategoria();  
                        break;
                    case 0: break;
                    default: 
                        Console.WriteLine("  X Opcion invalida."); 
                        break;
                }
                if (op != 0) Pausar();
            } while (op != 0);
        }

        static void Pausar()
        {
            Console.WriteLine("\n  Presione Enter para continuar...");
            Console.ReadLine();
        }
    }
}
