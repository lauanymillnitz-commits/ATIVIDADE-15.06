using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AULA_15._06.Models
{
    public class Contato
    {
    private string nome;
    private string telefone;

    public void SetNome(string nome)
    {
        this.nome = nome;
    }

    public string GetNome()
    {
        return nome;
    }

    public void SetTelefone(string telefone)
    {
        this.telefone = telefone;
    }

    public string GetTelefone()
    {
        return telefone;
    }
    }
}