using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECUAMODA_NEGOCIO
{
    public class Elipse : Figura
    {

        private double SemiejeMayor { get; set; }
        private double SemiejeMenor { get; set; }

        public Elipse(double semiejeMayor, double semiejeMenor) : base(ColorFigura.Amarillo)
        {
            SemiejeMayor = semiejeMayor;
            SemiejeMenor = semiejeMenor;
        }

        public override double CalcularArea()
        {
            return Math.PI * SemiejeMayor * SemiejeMenor;
        }

        public override double CalcularPerimetro()
        {
            return 2 * Math.PI * Math.Sqrt((SemiejeMayor * SemiejeMayor + SemiejeMenor * SemiejeMenor) / 2);
        }

        public override string Imprimir()
        {
            return $"Elipse - Semieje Mayor: {SemiejeMayor}, Semieje Menor: {SemiejeMenor}, Área: {CalcularArea():F2}, Perímetro: {CalcularPerimetro():F2}, Color: {Color}";
        }
    }

}
