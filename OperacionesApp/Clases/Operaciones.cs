using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace OperacionesApp.Clases
{
    public class Operaciones
    {
        public double Numero1 { get; set; }
        public double Numero2 { get; set; }

        public Operaciones(double n1, double n2)
        {
            Numero1 = n1;
            Numero2 = n2;
        }

        public double Sumar() => Numero1 + Numero2;
        public double Restar() => Numero1 - Numero2;
        public double Multiplicar() => Numero1 * Numero2;
        public double Dividir() => Numero2 != 0 ? Numero1 / Numero2 : double.NaN;
    }
}

