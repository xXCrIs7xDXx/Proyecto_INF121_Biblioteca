using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto_INF121_Biblioteca
{
    internal class wifi
    {
        private string compania;
        private int velocidad;

        public wifi()
        {
            compania = "Tigo";
            velocidad = 30;
        }
        public void mostrar()
        {
            Console.WriteLine("\n------- WIFI -------");
            Console.WriteLine("Compania: " + compania);
            Console.WriteLine("Velocidad: " + velocidad);
            Console.WriteLine("--------------------");
        }
    }
}
