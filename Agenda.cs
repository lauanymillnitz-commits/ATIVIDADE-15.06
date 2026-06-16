using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AULA_15._06.Models
{
    public class Agenda
    {
            private Contato contato;

    public void SetContato(Contato contato)
    {
        this.contato = contato;
    }

    public Contato GetContato()
    {
        return contato;
    }
    }
}