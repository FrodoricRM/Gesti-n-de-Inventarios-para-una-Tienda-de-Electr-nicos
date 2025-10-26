namespace T2_FP_G_5_.Formularios
{
    partial class FormRegistrarProducto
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
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.txtG5_nombre = new System.Windows.Forms.TextBox();
            this.cmboxG5_categoria = new System.Windows.Forms.ComboBox();
            this.txtG5_precio = new System.Windows.Forms.TextBox();
            this.txtG5_cantidad = new System.Windows.Forms.TextBox();
            this.btnG5_registrar = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Times New Roman", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(25, 30);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(119, 33);
            this.label1.TabIndex = 0;
            this.label1.Text = "Nombre: ";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Times New Roman", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(25, 109);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(148, 33);
            this.label2.TabIndex = 1;
            this.label2.Text = "Categorías: ";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Times New Roman", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(25, 194);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(134, 33);
            this.label3.TabIndex = 2;
            this.label3.Text = "Precio: s/. ";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Times New Roman", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(25, 281);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(131, 33);
            this.label4.TabIndex = 3;
            this.label4.Text = "Cantidad: ";
            // 
            // txtG5_nombre
            // 
            this.txtG5_nombre.Font = new System.Drawing.Font("Arial Narrow", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtG5_nombre.Location = new System.Drawing.Point(146, 32);
            this.txtG5_nombre.Name = "txtG5_nombre";
            this.txtG5_nombre.Size = new System.Drawing.Size(667, 30);
            this.txtG5_nombre.TabIndex = 4;
            // 
            // cmboxG5_categoria
            // 
            this.cmboxG5_categoria.Font = new System.Drawing.Font("Arial Narrow", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmboxG5_categoria.FormattingEnabled = true;
            this.cmboxG5_categoria.Items.AddRange(new object[] {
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
            this.cmboxG5_categoria.Location = new System.Drawing.Point(179, 111);
            this.cmboxG5_categoria.Name = "cmboxG5_categoria";
            this.cmboxG5_categoria.Size = new System.Drawing.Size(270, 32);
            this.cmboxG5_categoria.TabIndex = 5;
            // 
            // txtG5_precio
            // 
            this.txtG5_precio.Font = new System.Drawing.Font("Arial Narrow", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtG5_precio.Location = new System.Drawing.Point(179, 197);
            this.txtG5_precio.Name = "txtG5_precio";
            this.txtG5_precio.Size = new System.Drawing.Size(125, 30);
            this.txtG5_precio.TabIndex = 6;
            // 
            // txtG5_cantidad
            // 
            this.txtG5_cantidad.Font = new System.Drawing.Font("Arial Narrow", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtG5_cantidad.Location = new System.Drawing.Point(179, 281);
            this.txtG5_cantidad.Name = "txtG5_cantidad";
            this.txtG5_cantidad.Size = new System.Drawing.Size(100, 30);
            this.txtG5_cantidad.TabIndex = 7;
            // 
            // btnG5_registrar
            // 
            this.btnG5_registrar.BackColor = System.Drawing.Color.DarkRed;
            this.btnG5_registrar.Font = new System.Drawing.Font("Arial Narrow", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnG5_registrar.ForeColor = System.Drawing.Color.White;
            this.btnG5_registrar.Location = new System.Drawing.Point(641, 281);
            this.btnG5_registrar.Name = "btnG5_registrar";
            this.btnG5_registrar.Size = new System.Drawing.Size(135, 47);
            this.btnG5_registrar.TabIndex = 8;
            this.btnG5_registrar.Text = "Registrar";
            this.btnG5_registrar.UseVisualStyleBackColor = false;
            this.btnG5_registrar.Click += new System.EventHandler(this.btnG5_registrar_Click);
            // 
            // FormRegistrarProducto
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(867, 399);
            this.Controls.Add(this.btnG5_registrar);
            this.Controls.Add(this.txtG5_cantidad);
            this.Controls.Add(this.txtG5_precio);
            this.Controls.Add(this.cmboxG5_categoria);
            this.Controls.Add(this.txtG5_nombre);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "FormRegistrarProducto";
            this.Text = "FormRegistrarProducto";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtG5_nombre;
        private System.Windows.Forms.ComboBox cmboxG5_categoria;
        private System.Windows.Forms.TextBox txtG5_precio;
        private System.Windows.Forms.TextBox txtG5_cantidad;
        private System.Windows.Forms.Button btnG5_registrar;
    }
}