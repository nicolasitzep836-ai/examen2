namespace examen2
{
    partial class Form2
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
            this.BtnSuma = new System.Windows.Forms.Button();
            this.BtnResta = new System.Windows.Forms.Button();
            this.BtnDiv = new System.Windows.Forms.Button();
            this.BtnProducto = new System.Windows.Forms.Button();
            this.num1 = new System.Windows.Forms.TextBox();
            this.num2 = new System.Windows.Forms.TextBox();
            this.num3 = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // BtnSuma
            // 
            this.BtnSuma.BackColor = System.Drawing.Color.DarkGreen;
            this.BtnSuma.Location = new System.Drawing.Point(141, 27);
            this.BtnSuma.Name = "BtnSuma";
            this.BtnSuma.Size = new System.Drawing.Size(75, 23);
            this.BtnSuma.TabIndex = 0;
            this.BtnSuma.Text = "suma";
            this.BtnSuma.UseVisualStyleBackColor = false;
            // 
            // BtnResta
            // 
            this.BtnResta.BackColor = System.Drawing.Color.Blue;
            this.BtnResta.Location = new System.Drawing.Point(141, 71);
            this.BtnResta.Name = "BtnResta";
            this.BtnResta.Size = new System.Drawing.Size(75, 23);
            this.BtnResta.TabIndex = 1;
            this.BtnResta.Text = "resta";
            this.BtnResta.UseVisualStyleBackColor = false;
            // 
            // BtnDiv
            // 
            this.BtnDiv.BackColor = System.Drawing.Color.Yellow;
            this.BtnDiv.Location = new System.Drawing.Point(141, 100);
            this.BtnDiv.Name = "BtnDiv";
            this.BtnDiv.Size = new System.Drawing.Size(75, 23);
            this.BtnDiv.TabIndex = 2;
            this.BtnDiv.Text = "division";
            this.BtnDiv.UseVisualStyleBackColor = false;
            // 
            // BtnProducto
            // 
            this.BtnProducto.BackColor = System.Drawing.Color.Red;
            this.BtnProducto.Location = new System.Drawing.Point(141, 129);
            this.BtnProducto.Name = "BtnProducto";
            this.BtnProducto.Size = new System.Drawing.Size(75, 23);
            this.BtnProducto.TabIndex = 3;
            this.BtnProducto.Text = "porducto";
            this.BtnProducto.UseVisualStyleBackColor = false;
            // 
            // num1
            // 
            this.num1.BackColor = System.Drawing.SystemColors.HotTrack;
            this.num1.Location = new System.Drawing.Point(300, 29);
            this.num1.Name = "num1";
            this.num1.Size = new System.Drawing.Size(100, 20);
            this.num1.TabIndex = 4;
            this.num1.TextChanged += new System.EventHandler(this.num1_TextChanged);
            // 
            // num2
            // 
            this.num2.BackColor = System.Drawing.Color.DimGray;
            this.num2.Location = new System.Drawing.Point(300, 55);
            this.num2.Name = "num2";
            this.num2.Size = new System.Drawing.Size(100, 20);
            this.num2.TabIndex = 5;
            // 
            // num3
            // 
            this.num3.BackColor = System.Drawing.Color.IndianRed;
            this.num3.Location = new System.Drawing.Point(300, 81);
            this.num3.Name = "num3";
            this.num3.Size = new System.Drawing.Size(100, 20);
            this.num3.TabIndex = 6;
            // 
            // Form2
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.num3);
            this.Controls.Add(this.num2);
            this.Controls.Add(this.num1);
            this.Controls.Add(this.BtnProducto);
            this.Controls.Add(this.BtnDiv);
            this.Controls.Add(this.BtnResta);
            this.Controls.Add(this.BtnSuma);
            this.Name = "Form2";
            this.Text = "V";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button BtnSuma;
        private System.Windows.Forms.Button BtnResta;
        private System.Windows.Forms.Button BtnDiv;
        private System.Windows.Forms.Button BtnProducto;
        private System.Windows.Forms.TextBox num1;
        private System.Windows.Forms.TextBox num2;
        private System.Windows.Forms.TextBox num3;
    }
}