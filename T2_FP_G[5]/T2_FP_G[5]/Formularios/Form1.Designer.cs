namespace T2_FP_G_5_
{
    partial class Form1
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.lblG5_titulo = new System.Windows.Forms.Label();
            this.btnG5_registrar = new System.Windows.Forms.Button();
            this.btnG5_buscar = new System.Windows.Forms.Button();
            this.btnG5_ordenar = new System.Windows.Forms.Button();
            this.btnG5_stock = new System.Windows.Forms.Button();
            this.btnG5_salir = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblG5_titulo
            // 
            this.lblG5_titulo.AutoSize = true;
            this.lblG5_titulo.BackColor = System.Drawing.Color.Gainsboro;
            this.lblG5_titulo.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.lblG5_titulo.Font = new System.Drawing.Font("Times New Roman", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblG5_titulo.Location = new System.Drawing.Point(44, 22);
            this.lblG5_titulo.Name = "lblG5_titulo";
            this.lblG5_titulo.Size = new System.Drawing.Size(678, 36);
            this.lblG5_titulo.TabIndex = 0;
            this.lblG5_titulo.Text = "Gestión de Inventarios Para Una Tienda de Electrónicos\r\n";
            // 
            // btnG5_registrar
            // 
            this.btnG5_registrar.BackColor = System.Drawing.Color.Gainsboro;
            this.btnG5_registrar.Font = new System.Drawing.Font("Arial Narrow", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnG5_registrar.Location = new System.Drawing.Point(28, 157);
            this.btnG5_registrar.Name = "btnG5_registrar";
            this.btnG5_registrar.Size = new System.Drawing.Size(151, 47);
            this.btnG5_registrar.TabIndex = 1;
            this.btnG5_registrar.Text = "Registrar";
            this.btnG5_registrar.UseVisualStyleBackColor = false;
            this.btnG5_registrar.Click += new System.EventHandler(this.btnG5_registrar_Click);
            // 
            // btnG5_buscar
            // 
            this.btnG5_buscar.BackColor = System.Drawing.Color.Gainsboro;
            this.btnG5_buscar.Font = new System.Drawing.Font("Arial Narrow", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnG5_buscar.Location = new System.Drawing.Point(28, 282);
            this.btnG5_buscar.Name = "btnG5_buscar";
            this.btnG5_buscar.Size = new System.Drawing.Size(151, 47);
            this.btnG5_buscar.TabIndex = 2;
            this.btnG5_buscar.Text = "Buscar";
            this.btnG5_buscar.UseVisualStyleBackColor = false;
            this.btnG5_buscar.Click += new System.EventHandler(this.btnG5_buscar_Click);
            // 
            // btnG5_ordenar
            // 
            this.btnG5_ordenar.BackColor = System.Drawing.Color.Gainsboro;
            this.btnG5_ordenar.Font = new System.Drawing.Font("Arial Narrow", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnG5_ordenar.Location = new System.Drawing.Point(307, 159);
            this.btnG5_ordenar.Name = "btnG5_ordenar";
            this.btnG5_ordenar.Size = new System.Drawing.Size(151, 47);
            this.btnG5_ordenar.TabIndex = 3;
            this.btnG5_ordenar.Text = "Ordenar";
            this.btnG5_ordenar.UseVisualStyleBackColor = false;
            this.btnG5_ordenar.Click += new System.EventHandler(this.btnG5_ordenar_Click);
            // 
            // btnG5_stock
            // 
            this.btnG5_stock.BackColor = System.Drawing.Color.Gainsboro;
            this.btnG5_stock.Font = new System.Drawing.Font("Arial Narrow", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnG5_stock.Location = new System.Drawing.Point(307, 284);
            this.btnG5_stock.Name = "btnG5_stock";
            this.btnG5_stock.Size = new System.Drawing.Size(151, 47);
            this.btnG5_stock.TabIndex = 4;
            this.btnG5_stock.Text = "Stock";
            this.btnG5_stock.UseVisualStyleBackColor = false;
            this.btnG5_stock.Click += new System.EventHandler(this.btnG5_stock_Click);
            // 
            // btnG5_salir
            // 
            this.btnG5_salir.BackColor = System.Drawing.Color.DarkRed;
            this.btnG5_salir.Font = new System.Drawing.Font("Arial Narrow", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnG5_salir.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.btnG5_salir.Location = new System.Drawing.Point(600, 220);
            this.btnG5_salir.Name = "btnG5_salir";
            this.btnG5_salir.Size = new System.Drawing.Size(120, 45);
            this.btnG5_salir.TabIndex = 5;
            this.btnG5_salir.Text = "Salir";
            this.btnG5_salir.UseVisualStyleBackColor = false;
            this.btnG5_salir.Click += new System.EventHandler(this.btnG5_salir_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(828, 401);
            this.Controls.Add(this.btnG5_salir);
            this.Controls.Add(this.btnG5_stock);
            this.Controls.Add(this.btnG5_ordenar);
            this.Controls.Add(this.btnG5_buscar);
            this.Controls.Add(this.btnG5_registrar);
            this.Controls.Add(this.lblG5_titulo);
            this.Name = "Form1";
            this.Text = "SGITE v.1.0";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblG5_titulo;
        private System.Windows.Forms.Button btnG5_registrar;
        private System.Windows.Forms.Button btnG5_buscar;
        private System.Windows.Forms.Button btnG5_ordenar;
        private System.Windows.Forms.Button btnG5_stock;
        private System.Windows.Forms.Button btnG5_salir;
    }
}

