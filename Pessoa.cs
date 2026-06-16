using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AULA_15._06.Models
{
    public class Pessoa
    {
         private int idade;

    public bool SetIdade(int idade)
    {
        this.idade = idade;

        if (idade >= 18)
        {
            Console.WriteLine("Pessoa maior de idade.");
            return true;
        }
        else
        {
            Console.WriteLine("Pessoa menor de idade.");
            return false;
        }
    }

    public int GetIdade()
    {
        return idade;
    }
    }
}