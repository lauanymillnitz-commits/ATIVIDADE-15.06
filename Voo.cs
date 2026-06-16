using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AULA_15._06.Models
{
    public class Voo
    {
        
    private int numeroVoo;
    private string origem;
    private string destino;

    public void SetNumeroVoo(int numeroVoo)
    {
        this.numeroVoo = numeroVoo;
    }

    public int GetNumeroVoo()
    {
        return numeroVoo;
    }

    public void SetOrigem(string origem)
    {
        if (origem != destino)
        {
            this.origem = origem;
        }
        else
        {
            Console.WriteLine("Erro: origem e destino não podem ser iguais.");
        }
    }

    public string GetOrigem()
    {
        return origem;
    }

    public void SetDestino(string destino)
    {
        if (destino != origem)
        {
            this.destino = destino;
        }
        else
        {
            Console.WriteLine("Erro: destino e origem não podem ser iguais.");
        }
    }

    public string GetDestino()
    {
        return destino;
    }
    }
}