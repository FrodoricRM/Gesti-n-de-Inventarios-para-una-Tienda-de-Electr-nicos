using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace T2_FP_G_5_.Clases
{
    public class Producto
    {
        public string G5_Nombre { get; set; }
        public string G5_Categoria { get; set; }
        public double G5_Precio { get; set; }
        public int G5_Cantidad { get; set; }

        public Producto(string nombre, string categoria, double precio,  int cantidad)
        {
            G5_Nombre = nombre;
            G5_Categoria = categoria;
            G5_Precio = precio;
            G5_Cantidad = cantidad;
        }
    }
}
