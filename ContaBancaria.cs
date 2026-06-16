using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AULA_15._06.Models
{
    public class ContaBancaria
    {
         private string _numeroConta = "";
        public string NumeroConta
        {
            get { return _numeroConta; }
            set { _numeroConta = value; }
        }

        private double _saldo;
        public double Saldo
        {
            get { return _saldo; }
        }

        public ContaBancaria(string numeroConta, double saldoInicial = 0)
        {
            _numeroConta = numeroConta;
            _saldo = saldoInicial;
        }
        public void Depositar(double valor)
        {
            if (valor > 0)
            {
                _saldo = _saldo + valor;
                Console.WriteLine($"Depósito de R$ {valor} realizado com sucesso!");
            }
            else
            {
                Console.WriteLine("Erro: Valor de depósito deve ser maior que zero!");
            }
        }
        public void Sacar(double valor)
        {
            if (valor > 0)
            {
                if (valor <= _saldo)
                {
                    _saldo = _saldo - valor;
                    Console.WriteLine($"Saque de R$ {valor} realizado com sucesso!");
                }
                else
                {
                    Console.WriteLine("Erro: Saldo insuficiente!");
                }
            }
            else
            {
                Console.WriteLine("Erro: Valor de saque deve ser maior que zero!");
            }
        }
    }
}