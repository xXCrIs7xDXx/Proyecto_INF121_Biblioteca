using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace Proyecto_INF121_Biblioteca
{
    internal class Literatura:Libro
    {
        private string tipo;

        public Literatura()
        {
            tipo = "Novela";
        }

        public Literatura(String nombre, int NroPag, string autor, string tipo):base(nombre, autor, NroPag)
        {
            this.tipo= tipo;
        }

        public void mostrar()
        {
            Console.WriteLine("\n--------- Libro Literatura --------");
            Console.WriteLine("Tipo: "+tipo);
            base.mostrar();
        }
    }
}
