using System;
namespace BorahaeCoffee.Clases
{
    internal class Pedido
    {
        public int NumeroPedido { get; set; }
        public string NombreCliente { get; set; }
        public string ProductoSolicitado { get; set; }
        public int Cantidad { get; set; }
        public double PrecioUnitario { get; set; }
        public double Total => Cantidad * PrecioUnitario;
        public string Estado { get; set; } = "Pendiente";

        public override string ToString()
        {
            return $"Pedido #{NumeroPedido} | {NombreCliente} | {ProductoSolicitado} x{Cantidad} | Total: Bs {Total:F2} | {Estado}";
        }
    }
}
