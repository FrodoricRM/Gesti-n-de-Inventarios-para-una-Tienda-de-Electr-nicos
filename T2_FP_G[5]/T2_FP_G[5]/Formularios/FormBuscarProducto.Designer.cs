namespace T2_FP_G_5_.Formularios
{
    partial class FormBuscarProducto
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.btnG5_buscar = new System.Windows.Forms.Button();
            this.txtG5_buscador = new System.Windows.Forms.TextBox();
            this.dgvG5_Resultados = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgvG5_Resultados)).BeginInit();
            this.SuspendLayout();
            // 
            // btnG5_buscar
            // 
            this.btnG5_buscar.Font = new System.Drawing.Font("Arial Narrow", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnG5_buscar.Location = new System.Drawing.Point(630, 78);
            this.btnG5_buscar.Name = "btnG5_buscar";
            this.btnG5_buscar.Size = new System.Drawing.Size(158, 51);
            this.btnG5_buscar.TabIndex = 0;
            this.btnG5_buscar.Text = "Buscar";
            this.btnG5_buscar.UseVisualStyleBackColor = true;
            this.btnG5_buscar.Click += new System.EventHandler(this.btnG5_buscar_Click);
            // 
            // txtG5_buscador
            // 
            this.txtG5_buscador.Font = new System.Drawing.Font("Arial Narrow", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtG5_buscador.Location = new System.Drawing.Point(12, 22);
            this.txtG5_buscador.Name = "txtG5_buscador";
            this.txtG5_buscador.Size = new System.Drawing.Size(698, 38);
            this.txtG5_buscador.TabIndex = 1;
            // 
            // dgvG5_Resultados
            // 
            this.dgvG5_Resultados.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvG5_Resultados.Location = new System.Drawing.Point(28, 177);
            this.dgvG5_Resultados.Name = "dgvG5_Resultados";
            this.dgvG5_Resultados.RowHeadersWidth = 51;
            this.dgvG5_Resultados.RowTemplate.Height = 24;
            this.dgvG5_Resultados.Size = new System.Drawing.Size(682, 133);
            this.dgvG5_Resultados.TabIndex = 2;
            // 
            // FormBuscarProducto
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(858, 338);
            this.Controls.Add(this.dgvG5_Resultados);
            this.Controls.Add(this.txtG5_buscador);
            this.Controls.Add(this.btnG5_buscar);
            this.Name = "FormBuscarProducto";
            this.Text = "FormBuscarProducto";
            ((System.ComponentModel.ISupportInitialize)(this.dgvG5_Resultados)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnG5_buscar;
        private System.Windows.Forms.TextBox txtG5_buscador;
        private System.Windows.Forms.DataGridView dgvG5_Resultados;
    }
}