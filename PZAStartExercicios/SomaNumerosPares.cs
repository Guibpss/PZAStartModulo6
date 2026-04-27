using System;
using System.Collections.Generic;
using System.Text;

namespace PZAStartExercicios
{
    public static class SomaNumerosPares
    {

        public static void SomaPares()
        {
            Console.WriteLine("Digite um número inteiro positivo:");
            string? entrada = Console.ReadLine();

            if (!int.TryParse(entrada, out int numero) || numero < 0)
            {
                Console.WriteLine("Entrada invalida, Digite um numero inteiro positivo");
                return;
            }

            int somaPares = 0;

            for (int i = 0; i <= numero; i += 2)
            {
                somaPares += i;
            }

            Console.WriteLine($"A soma dos números pares até {numero} é: {somaPares}");

        }
    }
}
