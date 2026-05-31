using System;
namespace BorahaeCoffee.Clases
{
    internal class Categoria
    {
        public string Nombre { get; set; }
        public string Descripcion { get; set; }

        public override string ToString()
        {
            return $"{Nombre} - {Descripcion}";
        }
    }
}
