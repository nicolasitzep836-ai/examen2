namespace examen2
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
            this.Lbl1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.textuser1 = new System.Windows.Forms.TextBox();
            this.textuser2 = new System.Windows.Forms.TextBox();
            this.BtnIngresar = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // Lbl1
            // 
            this.Lbl1.AutoSize = true;
            this.Lbl1.Location = new System.Drawing.Point(254, 74);
            this.Lbl1.Name = "Lbl1";
            this.Lbl1.Size = new System.Drawing.Size(75, 13);
            this.Lbl1.TabIndex = 0;
            this.Lbl1.Text = "usuario (junior)";
            this.Lbl1.Click += new System.EventHandler(this.Lbl1_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(230, 106);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(141, 13);
            this.label2.TabIndex = 1;
            this.label2.Text = "contraseña (544+40)(54410)";
            // 
            // textuser1
            // 
            this.textuser1.Location = new System.Drawing.Point(422, 47);
            this.textuser1.Name = "textuser1";
            this.textuser1.Size = new System.Drawing.Size(100, 20);
            this.textuser1.TabIndex = 2;
            this.textuser1.Text = "txtconclave";
            // 
            // textuser2
            // 
            this.textuser2.Location = new System.Drawing.Point(476, 74);
            this.textuser2.Name = "textuser2";
            this.textuser2.Size = new System.Drawing.Size(100, 20);
            this.textuser2.TabIndex = 3;
            this.textuser2.Text = "txtconclave";
            // 
            // BtnIngresar
            // 
            this.BtnIngresar.Location = new System.Drawing.Point(581, 45);
            this.BtnIngresar.Name = "BtnIngresar";
            this.BtnIngresar.Size = new System.Drawing.Size(75, 23);
            this.BtnIngresar.TabIndex = 4;
            this.BtnIngresar.Text = "ingresar";
            this.BtnIngresar.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.BtnIngresar);
            this.Controls.Add(this.textuser2);
            this.Controls.Add(this.textuser1);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.Lbl1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label Lbl1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox textuser1;
        private System.Windows.Forms.TextBox textuser2;
        private System.Windows.Forms.Button BtnIngresar;
    }
}

