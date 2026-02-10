using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp4
{
    public partial class Ejercicio4 : Form
    {
        public Ejercicio4()
        {
            InitializeComponent();
        }

        private void btnSumar_Click(object sender, EventArgs e)
        {
            
        {
            int n1 = int.Parse(txtNumero1.Text);
            int n2 = int.Parse(txtNumero2.Text);
            lblSuma.Text = (n1 + n2).ToString();
        }

    }
}
}
