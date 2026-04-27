using System;
using System.Collections.Generic;
using System.Text;

namespace PZAStartExercicios
{
    public static class CadastroProduto
    {

        public static void CadastroDeProduto()
        {
            List<Produto> produtos = new List<Produto>();
            int contador = 1;
            bool executando = true;

            while (executando)
            {
                Console.WriteLine("------ SISTEMA DE ESTOQUE ------");
                Console.WriteLine("1 - Cadastrar Produto");
                Console.WriteLine("2 - Listar Produtos");
                Console.WriteLine("3 - Atualizar Produto");
                Console.WriteLine("4 - Excluir Produto");
                Console.WriteLine("0 - Sair");
                Console.WriteLine("Escolha uma opção: ");

                string? opcao = Console.ReadLine();
                Console.WriteLine();

                switch (opcao)
                {
                    case "1":
                        CadastarProduto(produtos, ref contador);
                        break;

                    case "2":
                        ListarProdutos(produtos);
                        break;

                    case "3":
                        AtualizarProduto(produtos);
                        break;

                    case "4":
                        ExcluirProduto(produtos);
                        break;

                    case "0":
                        executando = false;
                        Console.WriteLine("Operação Encerrada com Sucesso Até logo.");
                        break;

                    default:
                        Console.WriteLine("Opção inválida para o sistema, tente novamente!");
                        break;
                }

            }

            void ExcluirProduto(List<Produto> produtos)
            {
                Console.WriteLine("Digite o ID do produto a excluir: ");
                if (int.TryParse(Console.ReadLine(), out int id))
                {
                    Produto? produto = produtos.FirstOrDefault(p => p.Id == id);
                    if (produto != null)
                    {
                        produtos.Remove(produto);
                        Console.WriteLine($"Produto excluído com sucesso: {id} - {produto}");
                    }
                    else
                    {
                        Console.WriteLine("Produto não econtrado");
                    }

                }

            }

            void AtualizarProduto(List<Produto> produtos)
            {
                Console.Write("Digite o ID do produto a atualizar: ");
                if (int.TryParse(Console.ReadLine(), out int id))
                {
                    Produto? produto = produtos.FirstOrDefault(p => p.Id == id);
                    if (produto != null)
                    {
                        Console.Write("Novo preço: ");
                        decimal novoPreco = decimal.Parse(Console.ReadLine()!);

                        Console.Write("Novo quantidade: ");
                        int novoQuantidade = int.Parse(Console.ReadLine()!);

                        produto.AtualizarPreco(novoPreco);
                        produto.AtualizarQuantidade(novoQuantidade);

                        Console.WriteLine("Produto atualizado com sucesso!");
                    }
                    else
                    {
                        Console.WriteLine("Produto não encontrado!");
                    }
                }
            }

            void ListarProdutos(List<Produto> produtos)
            {
                if (produtos.Count == 0)
                    Console.WriteLine("Nenhum produto Cadastrado.");
                else
                {
                    Console.WriteLine("--- LISTA DE PRODUTOS ---");
                    foreach (var p in produtos)
                    {
                        Console.WriteLine(p);
                    }
                }

            }

            void CadastarProduto(List<Produto> produtos, ref int contador)
            {
                Console.Write("Digite o nome do produto: ");
                string? nome = Console.ReadLine();

                Console.Write("Digite o preço: ");
                if (!decimal.TryParse(Console.ReadLine(), out decimal preco) || preco <= 0)
                {
                    Console.WriteLine("Preço invalido");
                    return;
                }

                Console.Write("Digite a quantidade: ");
                if (!int.TryParse(Console.ReadLine(), out int quantidade) || quantidade < 0)
                {
                    Console.WriteLine("Quantidade invalido");
                    return;
                }

                Produto novo = new Produto(contador++, nome ?? "Sem nome", preco, quantidade);
                produtos.Add(novo);
                Console.WriteLine("Produto cadastrado com sucesso!");
            }
        }
    }
}
