using System;
using System.Collections.Generic;
using System.Text;

namespace PZAStartExercicios
{
    public static class Fibonacci
    {
        public static void SequenciaFibonacci() 
        {
            Console.WriteLine("----- SEQUENCIA DE FIBONACCI -----");
            Console.WriteLine("Quantos númerod da sequencia de fibonacci voce deseja gerar?");

            int quantidade = int.Parse(Console.ReadLine());

            Console.WriteLine("\nSequencia Fibonacci: ");

            int a = 0;
            int b = 1;

            for (int i = 0; i < quantidade; i++)
            {
                Console.WriteLine($"{a}");
                int proximo = a + b;
                a = b;
                b = proximo;
            }


        }
    }
}
