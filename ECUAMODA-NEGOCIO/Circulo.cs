using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECUAMODA_NEGOCIO
{
    public class Circulo : Figura
    {
        private double Radio { get; set; }        

        public Circulo(double radio) : base(ColorFigura.Gris)
        {
            Radio = radio;
        }

        public override double CalcularArea()
        {
            return Math.PI * Radio * Radio;
        }

        public override double CalcularPerimetro()
        {
            return 2 * Math.PI * Radio;
        }

        public override string Imprimir()
        {
            return $"Círculo - Radio: {Radio}, Área: {CalcularArea():F2}, Perímetro: {CalcularPerimetro():F2}, Color: {Color}";
        }
    }
}
