using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECUAMODA_NEGOCIO
{
    public abstract class Figura : IFigura
    {

        public ColorFigura Color { get; set; }

        public Figura(ColorFigura color)
        {
            Color = color;
        }

        public abstract double CalcularArea();

        public abstract double CalcularPerimetro();

        public abstract string Imprimir();
    }
}
