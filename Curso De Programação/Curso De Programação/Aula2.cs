using System.ComponentModel.Design;

namespace Curso_De_Programação
{
    internal class Aula2
    {
        public void ValorPar()
        {
            Console.WriteLine("Informe um valor");

            int numero = int.Parse(Console.ReadLine());

            if (numero % 2 == 0)
            {
                Console.WriteLine("Par");

            }
            else
            {

                Console.WriteLine("IMPAR");
            }
        }
    


        public void MaiorIdade()
        {
            Console.WriteLine("Informe sua Idade");

            int idade = int.Parse(Console.ReadLine());

            if (idade % 2 == 17) ;
            {
                Console.WriteLine("Você é menor de Idade");





            }
        }
    


        public void Avaliação()
        {
            int nota;
            Console.WriteLine("Informe sua nota");

            nota = int.Parse(Console.ReadLine());

            if (nota >= 7)
            {
                Console.WriteLine("Aprovado");
            }
            else if (nota >= 5)
            {
                Console.WriteLine("Recuperação");
            }
            else
            {
                Console.WriteLine("Reprovado");
            }

        }
    }
}




        
