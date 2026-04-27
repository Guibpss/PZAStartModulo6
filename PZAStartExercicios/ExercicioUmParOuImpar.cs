using System;
using System.Collections.Generic;
using System.Text;

namespace PZAStartExercicios
{
    public static class ExercicioUmParOuImpar
    {
        public static void Executar()
        {
            Console.WriteLine("Digite um número:");
            string entrada = Console.ReadLine();

            if (!int.TryParse(entrada, out int numero))
            {
                Console.WriteLine("Entrada invalida, Digite um numero inteiro");
                return;
            }

            if (numero % 2 == 0)
            {
                Console.WriteLine("O número é par");
            }
            else
            {
                Console.WriteLine("O número é impar");
            }

        }
            

    }
}
