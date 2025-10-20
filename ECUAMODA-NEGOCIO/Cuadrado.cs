using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECUAMODA_NEGOCIO
{
    public class Cuadrado : Figura
    {
        private double Lado { get; set; }

        public Cuadrado(double lado) : base(ColorFigura.Azul)
        {
            Lado = lado;
        }

        public override double CalcularArea()
        {
            return Lado * Lado;
        }

        public override double CalcularPerimetro()
        {
           return 4 * Lado;
        }

        public override string Imprimir()
        {
            return $"Cuadrado - Lado: {Lado}, Área: {CalcularArea():F2}, Perímetro: {CalcularPerimetro():F2}, Color: {Color}";
        }
    }
}
