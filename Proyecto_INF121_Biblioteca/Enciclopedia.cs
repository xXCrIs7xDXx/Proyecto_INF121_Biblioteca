using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto_INF121_Biblioteca
{
    internal class Enciclopedia:Libro 
    {
        private string tema, titulo;

        public Enciclopedia()
        {
            tema = "Ciencias Naturales";
            titulo = "Evolucion";
        }

        public Enciclopedia(string tema, string titulo, string nombre, string autor, int nroPag) : base(nombre, autor, nroPag) {
            this.tema = tema;
            this.titulo = titulo;
        }

        public void mostrar()
        {
            Console.WriteLine("\n--------- Libro Enciclopedia ----------");
            base.mostrar();
            Console.WriteLine("Tema: "+tema);
            Console.WriteLine("Titulo: "+titulo);
        }
    }
}
