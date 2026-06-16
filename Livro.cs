using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AULA_15._06.Models
{
    public class Livro
    {
         private string _titulo = "";
        public string Titulo
        {
            get { return _titulo; }
            set { _titulo = value; }
        }

        private string _autor = "";
        public string Autor
        {
            get { return _autor; }
            set { _autor = value; }
        }

        private int _numeroPaginas;
        public int NumeroPaginas
        {
            get { return _numeroPaginas; }
            set { _numeroPaginas = value; }
        }
    }
}