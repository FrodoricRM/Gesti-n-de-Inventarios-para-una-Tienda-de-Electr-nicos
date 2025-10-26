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
    public partial class FormCalcularStock : Form
    {
        public FormCalcularStock()
        {
            InitializeComponent();
        }

        private void btnG5_Calcular_Click(object sender, EventArgs e)
        {
            string categoria = cmboxG5_categoria2.Text;
            int total = Form1.G5_inventario.CalcularStockTotalPorCategoría(categoria);
            lblG5_resultado.Text = $"Stock total en categoría [{categoria}] = {total}";
        }
    }
}
