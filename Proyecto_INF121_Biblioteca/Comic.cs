using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto_INF121_Biblioteca
{
    internal class Comic:Revista
    {
        private string genero, SuperHeroe;

        public Comic()
        {
            genero = "Accion";
            SuperHeroe = "Hulk";
        }

        public Comic(string genero, string superheroe, int nroPag, string autor, string nombre):base(nombre, autor, nroPag)
        {
            this.genero = genero;
            this.SuperHeroe = superheroe;
        }
        public void mostrar()
        {
            Console.WriteLine("\n-------- Libro COMIC -------");
            base.mostrar();
            Console.WriteLine("Genero: "+genero);
            Console.WriteLine("Super Heroe: "+SuperHeroe);
            
        }

    }
}
