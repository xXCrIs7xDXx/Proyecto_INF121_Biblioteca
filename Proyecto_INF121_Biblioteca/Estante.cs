using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto_INF121_Biblioteca
{
    internal class Estante
    {
        private string material, color;
        private double tamanio;
        private int NroEnciclopedia, NroInfatil, NroLiteratura, NroComic, NroInformativo;
        Enciclopedia[] e = new Enciclopedia[5];
        Infantil[] i = new Infantil[6];
        Literatura[] l = new Literatura[5];
        Comic[] c = new Comic[10];
        Informativo[] In = new Informativo[10];

        public Estante()
        {
            material = "Madera";
            color = "Negro";
            tamanio = 20.99;
            NroComic = 0;
            NroInfatil = 0;
            NroLiteratura = 0;
            NroEnciclopedia = 0;
            NroInformativo = 0;
        }

        public void AddEnciclopedia(Enciclopedia x)
        {
            NroEnciclopedia++;
            e[NroEnciclopedia] = x;
        }

        public void AddInfantil(Infantil x)
        {
            NroInfatil++;
            i[NroInfatil] = x;
        }

        public void AddLiteratura(Literatura x)
        {
            NroLiteratura++;
            l[NroLiteratura] = x;
        }
        public void AddComic(Comic x)
        {
            NroComic++;
            c[NroComic] = x;
        }
        public void AddInformativo(Informativo x)
        {
            NroInformativo++;
            In[NroInformativo] = x;
        }

        public void mostrar()
        {
            Console.WriteLine("\n--------- Estante ---------");
            Console.WriteLine("Material: " + material);
            Console.WriteLine("Color: " + color);
            Console.WriteLine("Tamanio: " + tamanio);
            for (int i = 1; i <= NroComic; i++)
            {
                c[i].mostrar();
            }
            for (int i = 1; i <= NroEnciclopedia; i++)
            {
                e[i].mostrar();
            }
            for (int j = 1; j <= NroInfatil; j++)
            {
                i[j].mostrar();
            }
            for (int i = 1; i <= NroLiteratura; i++)
            {
                l[i].mostrar();
            }
            for (int i = 1; i <= NroInformativo; i++)
            {
                In[i].mostrar();
            }
        }
    }
}
