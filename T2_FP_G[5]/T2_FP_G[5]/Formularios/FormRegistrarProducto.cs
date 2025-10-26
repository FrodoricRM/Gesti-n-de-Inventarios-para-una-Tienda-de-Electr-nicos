using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using T2_FP_G_5_.Clases;
using System.IO;


namespace T2_FP_G_5_.Formularios
{
    public partial class FormRegistrarProducto : Form
    {
        public FormRegistrarProducto()
        {
            InitializeComponent();
        }

        private void btnG5_registrar_Click(object sender, EventArgs e)
        {
            try
            {
                Producto nuevo = new Producto(
                    txtG5_nombre.Text,
                    cmboxG5_categoria.Items[cmboxG5_categoria.SelectedIndex].ToString(),
                    double.Parse(txtG5_precio.Text), int.Parse(txtG5_cantidad.Text)            
                );

                Form1.G5_inventario.AgregarProducto(nuevo);
                MessageBox.Show("Producto registrado con éxito.");
                LimpiarCampos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }
        private void LimpiarCampos()
        {
            txtG5_nombre.Clear();
            cmboxG5_categoria.SelectedIndex = -1;
            txtG5_precio.Clear();
            txtG5_cantidad.Clear();
        }
    }
}
