using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AULA_15._06.Models
{
    public class Carro
    {
        private string _marca = "";
        public string Marca
        {
            get { return _marca; }
            set { _marca = value; }
        }

        private string _modelo = "";
        public string Modelo
        {
            get { return _modelo; }
            set { _modelo = value; }
        }

        private int _ano;
        public int Ano
        {
            get { return _ano; }
            set
            {
                if (value >= 1889)
                    _ano = value;
                else
                    Console.WriteLine("Erro: O primeiro carro foi inventado em 1886! Ano inválido.");
            }
        }

        public Carro(string marca, string modelo, int ano)
        {
            Marca = marca;
            Modelo = modelo;
            Ano = ano;  
        }
    }
}