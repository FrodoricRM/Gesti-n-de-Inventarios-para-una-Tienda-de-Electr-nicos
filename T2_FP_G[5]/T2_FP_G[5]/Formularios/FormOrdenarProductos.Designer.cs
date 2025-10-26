namespace T2_FP_G_5_.Formularios
{
    partial class FormOrdenarProductos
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
            this.dgvG5_Inventario = new System.Windows.Forms.DataGridView();
            this.btnG5_Ascendente = new System.Windows.Forms.Button();
            this.btnG5_Descendente = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvG5_Inventario)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvG5_Inventario
            // 
            this.dgvG5_Inventario.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvG5_Inventario.Location = new System.Drawing.Point(80, 71);
            this.dgvG5_Inventario.Name = "dgvG5_Inventario";
            this.dgvG5_Inventario.RowHeadersWidth = 51;
            this.dgvG5_Inventario.RowTemplate.Height = 24;
            this.dgvG5_Inventario.Size = new System.Drawing.Size(633, 236);
            this.dgvG5_Inventario.TabIndex = 0;
            // 
            // btnG5_Ascendente
            // 
            this.btnG5_Ascendente.Font = new System.Drawing.Font("Arial Narrow", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnG5_Ascendente.Location = new System.Drawing.Point(80, 375);
            this.btnG5_Ascendente.Name = "btnG5_Ascendente";
            this.btnG5_Ascendente.Size = new System.Drawing.Size(167, 46);
            this.btnG5_Ascendente.TabIndex = 1;
            this.btnG5_Ascendente.Text = "Ascendente";
            this.btnG5_Ascendente.UseVisualStyleBackColor = true;
            this.btnG5_Ascendente.Click += new System.EventHandler(this.btnG5_Ascendente_Click);
            // 
            // btnG5_Descendente
            // 
            this.btnG5_Descendente.Font = new System.Drawing.Font("Arial Narrow", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnG5_Descendente.Location = new System.Drawing.Point(531, 375);
            this.btnG5_Descendente.Name = "btnG5_Descendente";
            this.btnG5_Descendente.Size = new System.Drawing.Size(182, 46);
            this.btnG5_Descendente.TabIndex = 2;
            this.btnG5_Descendente.Text = "Descendente";
            this.btnG5_Descendente.UseVisualStyleBackColor = true;
            this.btnG5_Descendente.Click += new System.EventHandler(this.btnG5_Descendente_Click);
            // 
            // FormOrdenarProductos
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(839, 459);
            this.Controls.Add(this.btnG5_Descendente);
            this.Controls.Add(this.btnG5_Ascendente);
            this.Controls.Add(this.dgvG5_Inventario);
            this.Name = "FormOrdenarProductos";
            this.Text = "FormOrdenarProductos";
            this.Load += new System.EventHandler(this.FormOrdenarProductos_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvG5_Inventario)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvG5_Inventario;
        private System.Windows.Forms.Button btnG5_Ascendente;
        private System.Windows.Forms.Button btnG5_Descendente;
    }
}