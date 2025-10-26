using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace T2_FP_G_5_.Clases
{
    public class Inventario
    {
        public List<Producto> G5_listaProductos = new List<Producto>();
        public void AgregarProducto(Producto p)
        {
            if (string.IsNullOrWhiteSpace(p.G5_Nombre) || p.G5_Precio <= 0 || p.G5_Cantidad < 0)
            {
                throw new Exception("Datos incompletos o incorrectos.");
            }
            if (G5_listaProductos.Any(x => x.G5_Nombre.Equals(p.G5_Nombre, StringComparison.OrdinalIgnoreCase)))
            {
                throw new Exception("El producto ya existe en el inventario.");
            }
            G5_listaProductos.Add(p);
            GuardarProductoIndividual(p);
        }
        public List<Producto> BuscarPorNombre(string nombre)
        {
            return G5_listaProductos
                .Where(p => p.G5_Nombre != null &&
                            p.G5_Nombre.IndexOf(nombre, StringComparison.OrdinalIgnoreCase) >= 0)
                .ToList();
        }
        public List<Producto> OrdenarPorPrecio(bool ascendente = true)
        {
            return ascendente
                ? G5_listaProductos.OrderBy(p => p.G5_Precio).ToList()
                : G5_listaProductos.OrderByDescending(p => p.G5_Precio).ToList();
        }
        public int CalcularStockTotalPorCategoría(string categoria, int indice = 0, int total = 0)
        {
            if (indice >= G5_listaProductos.Count)
            {
                return total;
            }
            var producto = G5_listaProductos[indice];
            if (producto.G5_Categoria.Equals(categoria, StringComparison.OrdinalIgnoreCase))
            {
                total += producto.G5_Cantidad;
            }
            return CalcularStockTotalPorCategoría(categoria, indice + 1, total);
        }
        public void GuardarEnArchivo()
        {
            string rutaArchivo = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Inventario.txt");

            StringBuilder contenido = new StringBuilder();
            foreach (var p in G5_listaProductos)
            {
                contenido.AppendLine($"{p.G5_Nombre};{p.G5_Categoria};{p.G5_Precio};{p.G5_Cantidad}");
            }

            File.WriteAllText(rutaArchivo, contenido.ToString());
        }
        public void GuardarProductoIndividual(Producto p)
        {
            string rutaArchivo = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Inventario.txt");
            string linea = $"{p.G5_Nombre};{p.G5_Categoria};{p.G5_Precio};{p.G5_Cantidad}";
            File.AppendAllText(rutaArchivo, linea + Environment.NewLine);
        }
        public void CargarDesdeArchivo()
        {
            string rutaArchivo = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Inventario.txt");

            if (!File.Exists(rutaArchivo))
                return; 

            string[] lineas = File.ReadAllLines(rutaArchivo);
            foreach (string linea in lineas)
            {
                string[] partes = linea.Split(';');
                if (partes.Length == 4)
                {
                    Producto p = new Producto(
                        partes[0], 
                        partes[1],
                        double.Parse(partes[2]),
                        int.Parse(partes[3])
                    );
                    G5_listaProductos.Add(p);
                }
            }
        }
    }
}
