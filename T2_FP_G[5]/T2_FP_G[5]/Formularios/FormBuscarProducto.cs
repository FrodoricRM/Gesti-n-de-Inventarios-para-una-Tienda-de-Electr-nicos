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

namespace T2_FP_G_5_.Formularios
{
    public partial class FormBuscarProducto : Form
    {
        public FormBuscarProducto()
        {
            InitializeComponent();
        }

        private void btnG5_buscar_Click(object sender, EventArgs e)
        {
            var resultados = Form1.G5_inventario.BuscarPorNombre(txtG5_buscador.Text);
            dgvG5_Resultados.DataSource = resultados.ToList();
        }
    }
}
