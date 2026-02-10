using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp12
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnConvertir_Click(object sender, EventArgs e)
        {
           
        {
            double celsius;

            if (double.TryParse(txtCelsius.Text, out celsius))
            {
                double fahrenheit = (celsius * 9 / 5) + 32;
                lblResultado.Text = "Fahrenheit: " + fahrenheit.ToString("0.00");
            }
            else
            {
                lblResultado.Text = "Error: ingrese un número válido";
            }
        }

    }
}
}
