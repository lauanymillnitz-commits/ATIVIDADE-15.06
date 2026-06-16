using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AULA_15._06.Models
{
    public class Empresa
    {
         private string nome;
    private List<Colaborador> colaboradores = new List<Colaborador>();

    public void SetNome(string nome)
    {
        this.nome = nome;
    }

    public string GetNome()
    {
        return nome;
    }

    public void AdicionarColaborador(Colaborador c)
    {
        colaboradores.Add(c);
    }

    public double GetFolhaPagamento()
    {
        double total = 0;

        foreach (Colaborador c in colaboradores)
        {
            total += c.GetSalario();
        }

        return total;
    }
    }
}