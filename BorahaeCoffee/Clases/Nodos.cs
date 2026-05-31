using System;
namespace BorahaeCoffee.Clases
{
    internal class NodoProducto
    {
        public Producto Dato;
        public NodoProducto Siguiente = null;
    }

    internal class NodoCliente
    {
        public Cliente Dato;
        public NodoCliente Siguiente = null;
    }

    internal class NodoPedido
    {
        public Pedido Dato;
        public NodoPedido Siguiente = null;
    }

    internal class NodoVenta
    {
        public Venta Dato;
        public NodoVenta Siguiente = null;
        public NodoVenta Anterior = null;
    }

    internal class NodoCategoria
    {
        public Categoria Dato;
        public NodoCategoria Siguiente = null;
        public NodoCategoria Anterior = null;
    }

    internal class NodoAccion
    {
        public string Dato;
        public NodoAccion Siguiente = null;
    }

    internal class NodoArbol
    {
        public string Nombre;
        public bool EsCategoria;
        public NodoArbol HijoIzquierdo = null;  
        public NodoArbol HermanoDerecho = null; 
    }
}
