using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto_INF121_Biblioteca
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Lic. Estes seria el codigo solo por defecto y
            //con el leer, tambien implementado OuO
            wifi w=new wifi();
            Enciclopedia e=new Enciclopedia();
            Infantil infantil=new Infantil();
            Literatura l=new Literatura();
            Comic comic=new Comic();
            Repisa repisa=new Repisa();
            Informativo informativo=new Informativo();
            Biblioteca b=new Biblioteca();
            Estante estante=new Estante();
            estante.AddLiteratura(l);

            repisa.AddInfantil(infantil);
            repisa.AddLiteratura(l);
            repisa.AddComic(comic);
            repisa.AddEnciclopedia(e);
            repisa.AddInformativo(informativo);

            b.AddWifi(w);
            b.AddRepisa(repisa);
            b.AddEstantes(estante);
            b.mostrar();
            Console.ReadKey();
        }
    }
}
