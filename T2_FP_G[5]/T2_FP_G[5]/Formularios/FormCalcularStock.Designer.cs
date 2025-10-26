namespace T2_FP_G_5_.Formularios
{
    partial class FormCalcularStock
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
            this.btnG5_Calcular = new System.Windows.Forms.Button();
            this.cmboxG5_categoria2 = new System.Windows.Forms.ComboBox();
            this.lblG5_resultado = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // btnG5_Calcular
            // 
            this.btnG5_Calcular.Font = new System.Drawing.Font("Arial Narrow", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnG5_Calcular.Location = new System.Drawing.Point(340, 41);
            this.btnG5_Calcular.Name = "btnG5_Calcular";
            this.btnG5_Calcular.Size = new System.Drawing.Size(164, 48);
            this.btnG5_Calcular.TabIndex = 0;
            this.btnG5_Calcular.Text = "Calcular";
            this.btnG5_Calcular.UseVisualStyleBackColor = true;
            this.btnG5_Calcular.Click += new System.EventHandler(this.btnG5_Calcular_Click);
            // 
            // cmboxG5_categoria2
            // 
            this.cmboxG5_categoria2.Font = new System.Drawing.Font("Arial Narrow", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmboxG5_categoria2.FormattingEnabled = true;
            this.cmboxG5_categoria2.Items.AddRange(new object[] {
            "Computadoras y Laptops",
            "Componentes",
            "Periféricos",
            "Monitores y Pantallas",
            "Impresoras y Escáneres",
            "Accesorios",
            "Redes y Conectividad",
            "Celulares y Tablets",
            "Audio y Video",
            "Consolas y Videojuegos"});
            this.cmboxG5_categoria2.Location = new System.Drawing.Point(29, 50);
            this.cmboxG5_categoria2.Name = "cmboxG5_categoria2";
            this.cmboxG5_categoria2.Size = new System.Drawing.Size(270, 32);
            this.cmboxG5_categoria2.TabIndex = 6;
            // 
            // lblG5_resultado
            // 
            this.lblG5_resultado.AutoSize = true;
            this.lblG5_resultado.Font = new System.Drawing.Font("Arial Narrow", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblG5_resultado.Location = new System.Drawing.Point(80, 107);
            this.lblG5_resultado.Name = "lblG5_resultado";
            this.lblG5_resultado.Size = new System.Drawing.Size(0, 33);
            this.lblG5_resultado.TabIndex = 7;
            // 
            // FormCalcularStock
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(779, 171);
            this.Controls.Add(this.lblG5_resultado);
            this.Controls.Add(this.cmboxG5_categoria2);
            this.Controls.Add(this.btnG5_Calcular);
            this.Name = "FormCalcularStock";
            this.Text = "FormCalcularStock";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnG5_Calcular;
        private System.Windows.Forms.ComboBox cmboxG5_categoria2;
        private System.Windows.Forms.Label lblG5_resultado;
    }
}