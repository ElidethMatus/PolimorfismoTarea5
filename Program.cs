using System;
using System.Collections.Generic;
using System.Drawing;
using System.Runtime.Intrinsics.X86;
using Figura.Clases;
using Circulo1.Clases;
using Rectangulo1.Clases;

class Program
{
    static void Main()
    {
        Circulo c = new Circulo(5);
        Rectangulo r = new Rectangulo(4, 6);

        List<Forma> formas = new List<Forma>();
        formas.Add(c);
        formas.Add(r);

        foreach (var forma in formas)
        {
            Console.WriteLine($"{forma.Nombre} -> Área: {forma.CalcularArea()}");
        }
    }
}