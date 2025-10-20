using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECUAMODA_NEGOCIO
{
    public interface IFigura
    {
        double CalcularArea();
        double CalcularPerimetro();
        String Imprimir();
    }
}
