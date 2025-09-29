using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Producto.Modelos
{
    public class Productos
    {
        public String Nombre { get; set; }
        public String Codigo { get; set; }
        public double Precio { get; set; }
        public Boolean IVA { get; set; }
        public double Monto
        {
            get
            {
                //return IVA ? Precio * 1.15 : Precio;
                if (IVA) { return Monto * 1.15; }
                else return Monto;
            }
        }
            

    }
}
   