using System;
using System.Collections.Generic;
using System.Text;

namespace PZAStartExercicios
{
    public static class SomaContigua
    {

        public static void SomaContiguaNumeros()
        {

            int[] numeros = { -2, 1, -3, 4, -1, 2, 1, -5, 4 };

            int somaAtual = 0;
            int maiorSoma = int.MinValue;

            for (int i = 0; i < numeros.Length; i++)
            {
                somaAtual += numeros[i];
                if (somaAtual > maiorSoma)
                {
                    maiorSoma = somaAtual;
                }
                if (somaAtual < 0)
                {
                    somaAtual = 0;
                }
            }

            Console.WriteLine($"A maior soma contígua é: {maiorSoma}");
        }
    }
}
