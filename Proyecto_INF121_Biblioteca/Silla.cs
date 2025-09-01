using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto_INF121_Biblioteca
{
    internal class Silla
    {
        private string material, color;

        public Silla()
        {
            material = "Madera";
            color = "Rojo";
        }

        public void mostrar()
        {
            Console.WriteLine("\n----------Silla----------");
            Console.WriteLine("Material"+material);
            Console.WriteLine("Color"+color);
        }
    }
}
