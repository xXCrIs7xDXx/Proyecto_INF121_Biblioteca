using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto_INF121_Biblioteca
{
    internal class Persona
    {
        private string nombre;
        private int edad;
        private string genero;
        
        public Persona()
        {
            nombre = "Cristian";
            edad = 20;
            genero= "Masculino";
        }
        public Persona(string nombre, int edad, string genero)
        {
            this.nombre = nombre;
            this.edad = edad;
            this.genero = genero;
        }

        public void mostrar()
        {
            
            Console.WriteLine("Nombre: "+nombre);
            Console.WriteLine("Edad: "+edad);
            Console.WriteLine("Genero: "+genero);
        }
    }
}
