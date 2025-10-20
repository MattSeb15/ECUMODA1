using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECUAMODA_NEGOCIO
{
    public class ListaFiguras
    {
        
        private ArrayList figuras = new ArrayList();

        public void AgregarFigura(Figura figura)
        {
            figuras.Add(figura);
        }

        public Figura BuscarPorColor(ColorFigura color)
        {          

           foreach (Figura figura in figuras)
            {
                if (figura.Color == color)
                {
                    return figura;
                }
            }
            return null;
        }

        public void ImprimirMayorArea()
        {
            double mayorArea = 0;
            Figura figuraMayorArea = null;
            foreach (Figura figura in figuras)
            {
                double area = figura.CalcularArea();
                if (area > mayorArea)
                {
                    mayorArea = area;
                    figuraMayorArea = figura;
                }
            }
            if (figuraMayorArea != null)
            {
                Console.WriteLine("Figura con mayor área:");
                Console.WriteLine("Figura: " + figuraMayorArea.Imprimir());
                Console.WriteLine("Área: " + mayorArea);
            }
            else
            {
                Console.WriteLine("No hay figuras en la lista.");
            }
        }

        public Figura MenorPerimetro()
        {
            double menorPerimetro = double.MaxValue;
            Figura figuraMenorPerimetro = null;
            foreach (Figura figura in figuras)
            {
                double perimetro = figura.CalcularPerimetro();
                if (perimetro < menorPerimetro)
                {
                    menorPerimetro = perimetro;
                    figuraMenorPerimetro = figura;
                }
            }
            return figuraMenorPerimetro;
        }

        public void ImprimirTodas()
        {
            Console.WriteLine("Listado de todas las figuras:");
            foreach (Figura figura in figuras)
            {
                Console.WriteLine(figura.Imprimir());
            }
            Console.WriteLine();
        }




    }
}
