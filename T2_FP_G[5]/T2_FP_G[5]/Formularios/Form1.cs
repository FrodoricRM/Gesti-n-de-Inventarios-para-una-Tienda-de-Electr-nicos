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
using T2_FP_G_5_.Formularios;
using System.IO;


namespace T2_FP_G_5_
{
    public partial class Form1 : Form
    {
        public static Inventario G5_inventario = new Inventario();
        public Form1()
        {
            InitializeComponent();
        }

        private void btnG5_registrar_Click(object sender, EventArgs e)
        {
            new FormRegistrarProducto().ShowDialog();
        }

        private void btnG5_buscar_Click(object sender, EventArgs e)
        {
            new FormBuscarProducto().ShowDialog();
        }

        private void btnG5_ordenar_Click(object sender, EventArgs e)
        {
            new FormOrdenarProductos().ShowDialog();
        }

        private void btnG5_stock_Click(object sender, EventArgs e)
        {
            new FormCalcularStock().ShowDialog();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            G5_inventario.CargarDesdeArchivo();
        }

        private void btnG5_salir_Click(object sender, EventArgs e)
        {
            DialogResult resultado = MessageBox.Show(
                "¿Estás seguro de que deseas salir del programa?",
                "Confirmar salida",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (resultado == DialogResult.Yes)
            {
                Application.Exit(); 
            }
        }
    }
}
