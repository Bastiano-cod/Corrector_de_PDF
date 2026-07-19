namespace modp3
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
            this.label1 = new System.Windows.Forms.Label();
            this.lblArchivo = new System.Windows.Forms.Label();
            this.Seleccionarbtn = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.rotarbtn = new System.Windows.Forms.Button();
            this.Listobtn = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(51, 45);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(142, 16);
            this.label1.TabIndex = 0;
            this.label1.Text = "Archivo Seleccionado:";
            // 
            // lblArchivo
            // 
            this.lblArchivo.AutoSize = true;
            this.lblArchivo.Location = new System.Drawing.Point(199, 45);
            this.lblArchivo.Name = "lblArchivo";
            this.lblArchivo.Size = new System.Drawing.Size(182, 16);
            this.lblArchivo.TabIndex = 1;
            this.lblArchivo.Text = "Ningun archivo aeleccionado";
            // 
            // Seleccionarbtn
            // 
            this.Seleccionarbtn.Location = new System.Drawing.Point(104, 85);
            this.Seleccionarbtn.Name = "Seleccionarbtn";
            this.Seleccionarbtn.Size = new System.Drawing.Size(89, 23);
            this.Seleccionarbtn.TabIndex = 2;
            this.Seleccionarbtn.Text = "Seleccionar";
            this.Seleccionarbtn.UseVisualStyleBackColor = true;
            this.Seleccionarbtn.Click += new System.EventHandler(this.Seleccionarbtn_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(537, 56);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(105, 16);
            this.label3.TabIndex = 3;
            this.label3.Text = "Previsualizacion";
            // 
            // rotarbtn
            // 
            this.rotarbtn.Location = new System.Drawing.Point(97, 241);
            this.rotarbtn.Name = "rotarbtn";
            this.rotarbtn.Size = new System.Drawing.Size(75, 23);
            this.rotarbtn.TabIndex = 4;
            this.rotarbtn.Text = "Rotar";
            this.rotarbtn.UseVisualStyleBackColor = true;
            this.rotarbtn.Click += new System.EventHandler(this.rotarbtn_Click);
            // 
            // Listobtn
            // 
            this.Listobtn.Location = new System.Drawing.Point(97, 291);
            this.Listobtn.Name = "Listobtn";
            this.Listobtn.Size = new System.Drawing.Size(75, 23);
            this.Listobtn.TabIndex = 5;
            this.Listobtn.Text = "Listo";
            this.Listobtn.UseVisualStyleBackColor = true;
            this.Listobtn.Click += new System.EventHandler(this.Listobtn_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Location = new System.Drawing.Point(362, 85);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(426, 353);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 7;
            this.pictureBox1.TabStop = false;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.Listobtn);
            this.Controls.Add(this.rotarbtn);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.Seleccionarbtn);
            this.Controls.Add(this.lblArchivo);
            this.Controls.Add(this.label1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblArchivo;
        private System.Windows.Forms.Button Seleccionarbtn;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button rotarbtn;
        private System.Windows.Forms.Button Listobtn;
        private System.Windows.Forms.PictureBox pictureBox1;
    }
}

