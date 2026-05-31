using System;
namespace BorahaeCoffee.Clases
{
    internal class Producto
    {
        public int Codigo { get; set; }
        public string Nombre { get; set; }
        public double Precio { get; set; }
        public string Categoria { get; set; }
        public bool Disponible { get; set; }

        public override string ToString()
        {
            string estado = Disponible ? "Disponible" : "No disponible";
            return $"[{Codigo}] {Nombre} | Bs {Precio:F2} | {Categoria} | {estado}";
        }
    }
}
