using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp9
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnValidar_Click(object sender, EventArgs e)
        {
            
        {
            int numero;

            if (int.TryParse(txtNumero.Text, out numero))
            {
                lblResultado.Text = "Es un número válido";
                lblResultado.ForeColor = Color.Green;
            }
            else
            {
                lblResultado.Text = "Error: no es un número";
                lblResultado.ForeColor = Color.Red;
            }
        }

    }
}
}
