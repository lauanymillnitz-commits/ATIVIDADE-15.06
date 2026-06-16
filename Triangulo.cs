using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AULA_15._06.Models
{
    public class Triangulo
    {
         private double ladoA;
    private double ladoB;
    private double ladoC;

    public void SetLados(double a, double b, double c)
    {
        if (a + b > c && a + c > b && b + c > a)
        {
            ladoA = a;
            ladoB = b;
            ladoC = c;

            Console.WriteLine("Triângulo válido!");
        }
        else
        {
            Console.WriteLine("Erro: os lados não formam um triângulo válido.");
        }
    }

    public double GetLadoA()
    {
        return ladoA;
    }

    public double GetLadoB()
    {
        return ladoB;
    }

    public double GetLadoC()
    {
        return ladoC;
    }
    }
}