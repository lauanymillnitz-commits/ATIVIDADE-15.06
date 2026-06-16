using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AULA_15._06.Models
{
    public class Circulo
    {
         private double raio;

    public void SetRaio(double raio)
    {
        this.raio = raio;
    }

    public double GetRaio()
    {
        return raio;
    }

    public double GetDiametro()
    {
        return 2 * raio;
    }

    public double GetArea()
    {
        return Math.PI * raio * raio;
    }
    }
}