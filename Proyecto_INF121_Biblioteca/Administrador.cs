using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto_INF121_Biblioteca
{
    internal class Administrador:Persona
    {
        private int AniosExp;
        public Administrador():base()
        {
            AniosExp = 10;
        }

        public void mostrar()
        {
            Console.WriteLine("\n---------- ADMINISTRADOR ----------");
            base.mostrar();
            Console.WriteLine("Anios de Exp: "+AniosExp);
            Console.WriteLine("----------------------------------");
        }
    }
}
