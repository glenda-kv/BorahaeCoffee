using System;
namespace BorahaeCoffee.Clases
{
    internal class Venta
    {
        public int NumeroPedido { get; set; }
        public string NombreCliente { get; set; }
        public string Producto { get; set; }
        public double Total { get; set; }
        public string Fecha { get; set; }

        public override string ToString()
        {
            return $"Venta #{NumeroPedido} | {NombreCliente} | {Producto} | Bs {Total:F2} | {Fecha}";
        }
    }
}
