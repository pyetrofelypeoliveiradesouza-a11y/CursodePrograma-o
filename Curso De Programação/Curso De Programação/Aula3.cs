using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace Curso_De_Programação
{
    public class Aula3
    {
        //Switch
        public void AvaliaçãoSwitch()
        {
            int nota;
            Console.WriteLine("Informe sua nota");
            nota = int.Parse(Console.ReadLine());

            switch (nota)
            {

                case >= 7:
                    Console.WriteLine("Aprovado");
                    break;

                case >= 5:
                    Console.WriteLine("Recuperação");
                    break;

                default:
                    Console.WriteLine("Reprovado");
                    break;

            }
        }



                 public void CategoriaIdade()
        { 
            int nota;
            Console.WriteLine("Informe sua idade");
            nota = int.Parse(Console.ReadLine());

            switch (nota)
            {
                case >= 60:
                    Console.WriteLine("Idoso");
                    break;

                case >= 30:
                    Console.WriteLine("Adulto");
                    break;

                case >= 10:
                    Console.WriteLine("Adolecente");
                    break;


            }
        } 
    }
}