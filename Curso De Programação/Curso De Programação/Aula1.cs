using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace Curso_De_Programação
{
    internal class Aula1
    {
        //MÉTODO SOMAR 

        public void Soma()
        {
            int valor1;
            int valor2;

            Console.WriteLine("Informe o valor 1");
            valor1 = int.Parse(Console.ReadLine());

            Console.WriteLine("Informe o valor 2");
            valor2 = int.Parse(Console.ReadLine());

            Console.WriteLine($"Total: {valor1 + valor2}");

        }

        //Multiplicar

        public void Multiplicar()
        {
            int valor1;
            int valor2;

            Console.WriteLine("Informe o valor 1");
            valor1 = int.Parse(Console.ReadLine());

            Console.WriteLine("Informe o valor 2");
            valor2 = int.Parse(Console.ReadLine());

            Console.WriteLine($"Total: {valor1 * valor2}");
        }

        //Subtrair

        public void Subtrair()
        {

            int valor1;
            int valor2;

            Console.WriteLine("Informe o valor 1");
            valor1 = int.Parse(Console.ReadLine());

            Console.WriteLine("Informe o valor 2");
            valor2 = int.Parse(Console.ReadLine());

            Console.WriteLine($"Total: {valor1 - valor2}");
        }

         //Divisão

         public void Divisão()
        {

            int valor1;
            int valor2;

            Console.WriteLine("Informe o valor 1");
            valor1 = int.Parse(Console.ReadLine());

            Console.WriteLine("Informe o valor 2");
            valor2 = int.Parse(Console.ReadLine());

            Console.WriteLine($"Total: {valor1 / valor2}");
        }




        }

}
