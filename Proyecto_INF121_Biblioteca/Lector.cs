using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto_INF121_Biblioteca
{
    internal class Lector:Persona
    {
        Libro l;
        Revista r;

        public Lector():base()
        {
            l = new Libro();
            r = new Revista();
        }

        public void AddLibro(Libro x)
        {
            l = x;
        }

        public void AddRevista(Revista x)
        {
            r = x;
        }

        public void mostrar()
        {
            Console.WriteLine("\n----------- LECTOR -----------");
            base.mostrar();
            if (l!=null)
            {
                l.mostrar();
            }
            if (r != null)
            {
                r.mostrar();
            }
            Console.WriteLine("------------------------------");
        }
    }
}
