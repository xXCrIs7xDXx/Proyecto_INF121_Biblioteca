using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto_INF121_Biblioteca
{
    internal class Informativo:Revista
    {
        private int NroNoticias;

        public Informativo():base() {

            NroNoticias = 6;
        }

        public Informativo(int NroNot, string nombre, string autor, int nroPag):base(nombre, autor, nroPag)
        {
            NroNoticias = NroNot;

        }

        public void mostrar()
        {
            Console.WriteLine("\n------------Libro Informativo-----------");
            base.mostrar();
            Console.WriteLine("Nro de Noticias: "+NroNoticias);
        }
    }
}
