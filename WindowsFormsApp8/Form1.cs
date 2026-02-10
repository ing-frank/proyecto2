using System;
using System.Windows.Forms;

namespace WindowsFormsApp8
{
    public partial class Form1 : Form
    {
        int contador = 0;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
        }

        private void btnContador_Click(object sender, EventArgs e)
        {
            contador++;
            lblContador.Text = contador.ToString();
        }
    }
}


