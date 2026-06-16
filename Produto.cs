using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AULA_15._06.Models
{
    public class Produto
    {
            private string _nome = "";
        public string Nome
        {
            get { return _nome; }
            set { _nome = value; }
        }

        private double _preco;
        public double Preco
        {
            get { return _preco; }
            set
            {
                if (value >= 0)
                    _preco = value;
                else
                    Console.WriteLine("Erro: Preço não pode ser negativo!");
            }
        }

        private int _quantidade;
        public int Quantidade
        {
            get { return _quantidade; }
            set { _quantidade = value; }
        }
    }
}