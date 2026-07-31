using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace examen2
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void num1_TextChanged(object sender, EventArgs e)
        {
            int Num1 = int.Parse(TextNum1.Text);
            int Num2 = int.Parse(TextNum2.Text);
            int suma = Num1 + Num2;
            MessageBox.Show("el Resultado de la suma es " + suma);


        }
        private void BtnResta_Click(object sender, EventArgs e)
        {
            int Num1 = int.Parse(TextNum1.Text);
            int Num2 = int.Parse(TextNum2.Text);
            int Resta = Num1 – Num2;
            MessageBox.Show("El Resultado de la resta es" + Resta);
        } 


        private void BtnDiv_Click(object sender, EventArgs e)
        {
            float Num1 = float.Parse(TextNum1.Text);
            float Num2 =

        }
    }
}
