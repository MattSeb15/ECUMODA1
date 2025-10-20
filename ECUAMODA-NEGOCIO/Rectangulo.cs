using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECUAMODA_NEGOCIO
{
    public class Rectangulo : Figura
    {

        private double Base { get; set; }
        private double Altura { get; set; }

        public Rectangulo(double b, double h) : base(ColorFigura.Naranja)
        {
            Base = b;
            Altura = h;
        }

        public override double CalcularArea()
        {
           return Base * Altura;
        }

        public override double CalcularPerimetro()
        {
            return 2 * (Base + Altura);
        }

        public override string Imprimir()
        {
           return $"Rectángulo - Base: {Base}, Altura: {Altura}, Área: {CalcularArea():F2}, Perímetro: {CalcularPerimetro():F2}, Color: {Color}";
        }
    }
}
