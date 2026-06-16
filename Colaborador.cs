using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AULA_15._06.Models
{
    public class Colaborador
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

    public void SetSalario(double salario)
    {
        this.salario = salario;
    }

    public double GetSalario()
    {
        return salario;
    }
    }
}