using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AULA_15._06.Models
{
    public class Data
    {

        private int dia;
        private int mes;
        private int ano;

        public void SetDia(int dia)
        {
            int diasNoMes = ObterDiasNoMes();

            if (dia >= 1 && dia <= diasNoMes)
            {
                this.dia = dia;
            }
            else
            {
                Console.WriteLine("Dia inválido!");
            }
        }

        public int GetDia()
        {
            return dia;
        }

        public void SetMes(int mes)
        {
            if (mes >= 1 && mes <= 12)
            {
                this.mes = mes;
            }
            else
            {
                Console.WriteLine("Mês inválido!");
            }
        }

        public int GetMes()
        {
            return mes;
        }

        public void SetAno(int ano)
        {
            this.ano = ano;

            if (dia > ObterDiasNoMes())
            {
                Console.WriteLine("Data inválida para este ano/mês!");
                dia = 0;
            }
        }

        public int GetAno()
        {
            return ano;
        }

        private int ObterDiasNoMes()
        {
            switch (mes)
            {
                case 4:
                case 6:
                case 9:
                case 11:
                    return 30;

                case 2:
                    if ((ano % 4 == 0 && ano % 100 != 0) || (ano % 400 == 0))
                        return 29;
                    else
                        return 28;

                default:
                    return 31;
            }
        }
    }
}