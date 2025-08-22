using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Figura.Clases
{
    public class Forma
    {
        public string Nombre { get; set; }

        public Forma(string nombre)
        {
            Nombre = nombre;
        }

        public virtual double CalcularArea()
        {
            return 0.0; // Valor por defecto
        }
    }
}
