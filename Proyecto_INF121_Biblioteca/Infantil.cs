using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto_INF121_Biblioteca
{
    internal class Infantil: Libro
    {
        private int NroDibujos;
        public Infantil()
        {
            NroDibujos = 20;
        }

        public Infantil(string nombre, int nroPag, string autor, int NroDibujos) : base(nombre, autor, nroPag)
        {
            this.NroDibujos= NroDibujos;
        }

        public void mostrar()
        {
            Console.WriteLine("\n------------ Libro INFANTIL -----------");
            base.mostrar();
            Console.WriteLine("Nro de Dibujos: "+NroDibujos );
        }
    }
}
