using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace Proyecto_INF121_Biblioteca
{
    internal class Biblioteca
    {
        private string color, direccion, nombre;
        private int NroRepisas, NroEstantes, NroMesas, NroSillas;
        Estante[] e=new Estante[20];
        Repisa[] r=new Repisa[40];
        Mesa[] m=new Mesa[15];
        Silla[] s=new Silla[30];
        wifi w;

        public Biblioteca()
        {
            color = "Negro";
            direccion = "Av.Busch";
            nombre = "Municipal de La Paz";
            NroEstantes=0;
            NroMesas=2;
            NroSillas=5;
            NroRepisas=0;
            for (int i = 1; i <= NroMesas; i++)
            {
                m[i] = new Mesa();
            }
            for (int i = 1; i <= NroSillas; i++)
            {
                s[i] = new Silla();;
            }
        }
        public void AddRepisa(Repisa x)
        {
            NroRepisas++;
            r[NroRepisas]=x;
        }

        public void AddEstantes(Estante x)
        {
            NroEstantes++;
            e[NroEstantes] = x;
        }

        public void AddWifi(wifi x)
        {
            w = x;
        }

        public void mostrar()
        {
            Console.WriteLine("Color: "+color);
            Console.WriteLine("Direccion: "+direccion);
            Console.WriteLine("Nombre: "+nombre);
            Console.WriteLine("Nro de Estantes: "+NroEstantes);
            Console.WriteLine("Nro de Mesas: "+NroMesas);
            Console.WriteLine("Nro de Sillas: "+NroSillas);
            Console.WriteLine("Nro de Repisas: "+NroRepisas);
            for (int i=1; i<=NroEstantes; i++)
            {
                e[i].mostrar();
            }
            for (int i = 1; i <= NroMesas; i++)
            {
                m[i].mostrar();
            }
            for (int i = 1; i <= NroSillas; i++)
            {
                s[i].mostrar();
            }
            for (int i = 1; i <= NroRepisas; i++)
            {
                r[i].mostrar();
            }
        }

    }
}
