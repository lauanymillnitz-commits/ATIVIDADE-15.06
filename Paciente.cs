using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AULA_15._06.Models
{
    public class Paciente
    {
        
    private string nome;
    private double peso;

    public void SetNome(string nome)
    {
        this.nome = nome;
    }

    public string GetNome()
    {
        return nome;
    }

    public void SetPeso(double peso)
    {
        if (peso > 0)
        {
            this.peso = peso;
        }
        else
        {
            Console.WriteLine("Erro: o peso deve ser maior que zero.");
        }
    }

    public double GetPeso()
    {
        return peso;
    }
    }
}