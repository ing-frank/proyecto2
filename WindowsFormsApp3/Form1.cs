using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Optional: Add any initialization code here if needed when the form loads.
        }

        // This likely refers to a button click event for another part of your form.  Leave it if it's used elsewhere.
        private void button1_Click(object sender, EventArgs e)
        {
            // Add code here if this button has a specific function.  Otherwise, you can leave it empty.
        }

        // Code for Exercise 3: Displaying TextBox content in a Label
        private void btnMostrarTexto_Click(object sender, EventArgs e)
        {
           
        }

        private void txtEntrada_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void btnMostrarTexto_Click_1(object sender, EventArgs e)
        {
            lblResultado.Text = txtEntrada.Text;
        }
    }
}
