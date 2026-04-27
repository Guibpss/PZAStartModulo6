using System;
using System.Collections.Generic;
using System.Text;

namespace PZAStartExercicios
{
    public class Produto
    {
        public int Id { get; private set; }
        public string Nome { get; private set; } = string.Empty;
        public decimal Preco {  get; private set; }
        public int Quantidade { get; private set; }

        public Produto(int id, string nome, decimal preco, int quantidade) 
        { 
            Id = id;
            Nome = nome;
            Preco = preco;
            Quantidade = quantidade;
        
        }

        public void AtualizarPreco(decimal novoPreco) 
        {
            Preco = novoPreco;  
        
        }

        public void AtualizarQuantidade(int novaQuantidade)
        {
            Quantidade = novaQuantidade;

        }

        public decimal ValorTotalEstoque()
        {
            return Preco * Quantidade;

        }

        public override string ToString()
        {
            return $" {Id} - {Nome} | Preço: R$ {Preco:F2} | Qtde: {Quantidade} | Total: R$ {ValorTotalEstoque():F2}";
        }

    }
}
