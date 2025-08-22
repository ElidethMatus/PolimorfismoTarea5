using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Figura.Clases;

namespace Circulo1.Clases
{
    public class Circulo : Forma
    {
        public double Radio { get; set; }

        public Circulo(double radio) : base("Circulo")
        {
            Radio = radio;
        }

        public override double CalcularArea()
        {
            return Math.PI * Math.Pow(Radio, 2);
        }
    }
}