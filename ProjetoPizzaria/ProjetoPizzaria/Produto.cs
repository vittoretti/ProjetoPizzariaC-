using System;
using System.Collections.Generic;
using System.Text;

namespace ProjetoPizzaria
{
    public class Produto
    {
        public enum Categoria
        {
            Pizza,
            Bebida
        }
        public int Id { get; set; }
        public string Nome { get; set; }
        public string Descricao { get; set; }
        public decimal Preco { get; set; }
        public string Tamanho { get; set; }
        public Categoria Cat { get; set; }

        public Produto(int id, string nome, decimal preco, string desc, string tamanho, Categoria cat)
        {
            Id = id;
            Nome = nome;
            Preco = preco;
            Descricao = desc;
            Tamanho = tamanho;
            Cat = cat;
        }

        public override string ToString()
        {
            return $"{Id} - {Nome} (R$ {Preco:F2}) \n {Descricao} \n Tamanho:{Tamanho}"; 
        }

    }
}
