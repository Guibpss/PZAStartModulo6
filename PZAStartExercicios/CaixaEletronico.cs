using System;
using System.Collections.Generic;
using System.Text;

namespace PZAStartExercicios
{
    public static class CaixaEletronico
    {

        public static void CaixaEletronicoMetodo()
        {
            decimal saldo = 0;
            bool executando = true;

            while (executando)
            {
                Console.WriteLine("------ CAIXA ELETRONICO ------");
                Console.WriteLine("1 - Consultar Saldo");
                Console.WriteLine("2 - Depositar");
                Console.WriteLine("3 - Sacar");
                Console.WriteLine("0 - Sair");
                Console.WriteLine("Escolha uma opção: ");

                string? opcao = Console.ReadLine();
                Console.WriteLine();

                switch (opcao)
                {
                    case "1":
                        ConsultarSaldo(saldo);
                        break;

                    case "2":
                        saldo = Depositar(saldo);
                        break;

                    case "3":
                        saldo = Sacar(saldo);
                        break;

                    case "0":
                        executando = false;
                        Console.WriteLine("Operação Encerrada com Sucesso1 Até logo.");
                        break;

                    default:
                        Console.WriteLine("Opção inválida para o sistema, tente novamente!");
                        break;
                }

            }

            decimal Depositar(decimal valor)
            {
                Console.WriteLine("Digite o valor a se depositado: ");
                if (!decimal.TryParse(Console.ReadLine(), out valor) || valor <= 0)
                {
                    Console.WriteLine("Valor de deposito inválido.");
                    return saldo;
                }

                saldo += valor;

                return saldo;

            }

            decimal Sacar(decimal valor)
            {

                Console.WriteLine("Digite o valor a se depositado: ");
                if (!decimal.TryParse(Console.ReadLine(), out valor) || valor <= 0)
                {
                    Console.WriteLine("Valor inválido. Tente novamente");
                    return saldo;
                }

                if (saldo <= 0)
                {
                    Console.WriteLine("Saldo insuficiente para saque");
                    return saldo;
                }

                if (valor > saldo)
                {
                    Console.WriteLine("Saldo insuficiente para saque");
                    return saldo;
                }

                saldo -= valor;

                return saldo;
            }

            void ConsultarSaldo(decimal saldo)
            {
                Console.WriteLine($"Seu saldo atual é: R$ {saldo}");

            }
        }
    }
}
