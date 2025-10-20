using ECUAMODA_NEGOCIO;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECUMODA
{
    internal class Program
    {
        static void Main()
        {
            ListaFiguras lista = new ListaFiguras();

            Figura circulo = new Circulo(5);
            Figura rectangulo = new Rectangulo(3, 6);
            Figura cuadrado = new Cuadrado(4);
            Figura elipse = new Elipse(4, 2);   

            lista.AgregarFigura(circulo);
            lista.AgregarFigura(rectangulo);
            lista.AgregarFigura(cuadrado);
            lista.AgregarFigura(elipse);
           

            lista.ImprimirTodas();

            lista.ImprimirMayorArea();


            Figura menorPerimetro = lista.MenorPerimetro();
            if (menorPerimetro != null)
            {
                Console.WriteLine("Figura con menor perímetro:");
                Console.WriteLine(menorPerimetro.Imprimir());
            }
            else
            {
                Console.WriteLine("No hay figuras en la lista.");
            }

            ColorFigura colorBuscado = ColorFigura.Naranja;
            Figura figuraPorColor = lista.BuscarPorColor(colorBuscado);
            if(figuraPorColor != null)
            {
                Console.WriteLine("Figura encontrada por color:");
                Console.WriteLine(figuraPorColor.Imprimir());
            }
            else
            {
                Console.WriteLine("No se encontró ninguna figura con el color especificado.");
            }






        }
    }
}
