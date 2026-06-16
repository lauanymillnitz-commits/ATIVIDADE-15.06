using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AULA_15._06.Models
{
    public class Retangulo
    {
        private double b;
    private double altura;

    public void SetBase(double b)
    {
        this.b = b;
    }

    public double GetBase()
    {
        return b;
    }

    public void SetAltura(double altura)
    {
        this.altura = altura;
    }

    public double GetAltura()
    {
        return altura;
    }

    public double CalcularArea()
    {
        return b * altura;
    }
    }
}