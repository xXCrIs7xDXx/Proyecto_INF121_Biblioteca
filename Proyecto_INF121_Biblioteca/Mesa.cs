using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto_INF121_Biblioteca
{
    internal class Mesa
    {
        private string material, color;
        private double tamanio;

        public Mesa()
        {
            material = "Madera";
            color = "Negro";
            tamanio = 20.20;
        }

        public void mostrar()
        {
            Console.WriteLine("--------- MESA ---------");
            Console.WriteLine("Material: "+material);
            Console.WriteLine("Color: "+color);
            Console.WriteLine("Tamanio: "+tamanio);
        }
    }
}
