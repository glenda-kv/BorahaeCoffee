using System;
namespace BorahaeCoffee.Clases
{
    internal class Cliente
    {
        public int Numero { get; set; }
        public string Nombre { get; set; }
        public string Telefono { get; set; }

        public override string ToString()
        {
            return $"Cliente #{Numero}: {Nombre} | Tel: {Telefono}";
        }
    }
}
