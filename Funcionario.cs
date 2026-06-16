using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AULA_15._06.Models
{
    public class Funcionario
    {
         private string nome;
    private double salario;

    public void SetNome(string nome)
    {
        this.nome = nome;
    }

    public string GetNome()
    {
        return nome;
    }

    public void SetSalario(double novoSalario)
    {
        if (novoSalario >= salario)
        {
            salario = novoSalario;
            Console.WriteLine("Salário atualizado com sucesso.");
        }
        else
        {
            Console.WriteLine("Erro: o salário não pode ser reduzido.");
        }
    }

    public double GetSalario()
    {
        return salario;
    }
    }
}