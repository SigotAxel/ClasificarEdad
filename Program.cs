using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace clasificarEdad
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Ingrese su edad");
            double edad = Convert.ToDouble(Console.ReadLine());

            if (edad <= 0 && edad >= 120)
                Console.WriteLine("Edad no validad");

            else if (edad < 18)
                Console.WriteLine("No puedes ingresar");

            else if (edad >= 18 && edad <= 65)
                Console.WriteLine("Puede ingresar al evento");

            else

                Console.WriteLine("Puede ingresar con descuento especial");
        }
    }
}
