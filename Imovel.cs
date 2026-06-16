using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AULA_15._06.Models
{
    public class Imovel
    {
           private string endereco;
    private double valor;

    public void SetEndereco(string endereco)
    {
        this.endereco = endereco;
    }

    public string GetEndereco()
    {
        return endereco;
    }

    public void SetValor(double valor)
    {
        this.valor = valor;
    }

    public double GetValor()
    {
        return valor;
    }

    public void AplicarDesconto(double porcentagem)
    {
        valor = valor - (valor * porcentagem / 100);
    }
    }
}