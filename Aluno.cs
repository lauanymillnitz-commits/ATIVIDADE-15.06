using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AULA_15._06.Models
{
    public class Aluno
    {

        private string _nome = "";
        public string Nome
        {
            get { return _nome; }
            set { _nome = value; }
        }


        private int _matricula;
        public int matricula
        {
            get { return _matricula; }
            set { _matricula = value; }
        }


        private double _nota;
        public double Nota{
            get
            { return _nota; }
            set 
            { 
                if (value >= 0 && value <= 10)
                    _nota = value;
                else
                    Console.WriteLine("Erro: Nota deve ser entre 0 e 10!");
            }
        }
    }
}