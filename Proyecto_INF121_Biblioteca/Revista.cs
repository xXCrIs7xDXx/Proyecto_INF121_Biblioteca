using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto_INF121_Biblioteca
{
    internal class Revista
    {
        private String nombre, autor;
        private int NroPag;

        public Revista() {
            nombre = "Jorge";
            NroPag = 500;
            autor = "Elio Gomez";
        }

        public Revista(string nombre, string autor, int nroPag)
        {
            this.nombre = nombre;
            this.autor = autor;
            NroPag = nroPag;
        }

        public void mostrar()
        {
            Console.WriteLine("Nombre: " + nombre);
            Console.WriteLine("Nro de Paginas: " + NroPag);
            Console.WriteLine("Autor: " + autor);
        }
    }
}
