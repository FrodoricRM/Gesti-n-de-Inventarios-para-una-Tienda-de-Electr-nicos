using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace T2_FP_G_5_.Formularios
{
    public partial class FormOrdenarProductos : Form
    {
        public FormOrdenarProductos()
        {
            InitializeComponent();
        }
        private void FormOrdenarProductos_Load(object sender, EventArgs e)
        {
            dgvG5_Inventario.DataSource = null;
            dgvG5_Inventario.DataSource = Form1.G5_inventario.G5_listaProductos;
        }
        private void btnG5_Ascendente_Click(object sender, EventArgs e)
        {
            dgvG5_Inventario.DataSource = null;
            dgvG5_Inventario.DataSource = Form1.G5_inventario.OrdenarPorPrecio(true);
        }

        private void btnG5_Descendente_Click(object sender, EventArgs e)
        {
            dgvG5_Inventario.DataSource = null;
            dgvG5_Inventario.DataSource = Form1.G5_inventario.OrdenarPorPrecio(false);
        }

        
    }
}
