using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp16
{
    public partial class Form1 : Form
    {
        double numero1 = 0;
        string operacion = "";
        public Form1()
        {
            InitializeComponent();
        }

        private void button11_Click(object sender, EventArgs e)
        {
           
        {
            Button btn = (Button)sender;
            numero1 = double.Parse(txtPantalla.Text);
            operacion = btn.Text;
            txtPantalla.Clear();
        }

        }

        private void Form1_Load(object sender, EventArgs e)
        {
           

        }

        private void btn1_Click(object sender, EventArgs e)
        {
           
        {
            Button btn = (Button)sender;
            txtPantalla.Text += btn.Text;
        }

    }

        private void btn0_Click(object sender, EventArgs e)
        {
           
        {
            Button btn = (Button)sender;
            txtPantalla.Text += btn.Text;
        }

    }

        private void btn2_Click(object sender, EventArgs e)
        {
            
        {
            Button btn = (Button)sender;
            txtPantalla.Text += btn.Text;
        }

    }

        private void btn3_Click(object sender, EventArgs e)
        {
            
        {
            Button btn = (Button)sender;
            txtPantalla.Text += btn.Text;
        }

    }

        private void btn4_Click(object sender, EventArgs e)
        {
           
        {
            Button btn = (Button)sender;
            txtPantalla.Text += btn.Text;
        }

    }

        private void btn5_Click(object sender, EventArgs e)
        {
           
        {
            Button btn = (Button)sender;
            txtPantalla.Text += btn.Text;
        }

    }

        private void btn6_Click(object sender, EventArgs e)
        {
            
        {
            Button btn = (Button)sender;
            txtPantalla.Text += btn.Text;
        }

    }

        private void btn7_Click(object sender, EventArgs e)
        {
          
        {
            Button btn = (Button)sender;
            txtPantalla.Text += btn.Text;
        }

    }

        private void btn8_Click(object sender, EventArgs e)
        {
           
        {
            Button btn = (Button)sender;
            txtPantalla.Text += btn.Text;
        }

    }

        private void btn9_Click(object sender, EventArgs e)
        {
            
        {
            Button btn = (Button)sender;
            txtPantalla.Text += btn.Text;
        }

    }

        private void btnSuma_Click(object sender, EventArgs e)
        {
            
        {
            Button btn = (Button)sender;
            numero1 = double.Parse(txtPantalla.Text);
            operacion = btn.Text;
            txtPantalla.Clear();
        }

    }

        private void btnResta_Click(object sender, EventArgs e)
        {
            
        {
            Button btn = (Button)sender;
            numero1 = double.Parse(txtPantalla.Text);
            operacion = btn.Text;
            txtPantalla.Clear();
        }

        {
            Button btn = (Button)sender;
            numero1 = double.Parse(txtPantalla.Text);
            operacion = btn.Text;
            txtPantalla.Clear();
        }

    }

        private void btnMultiplicar_Click(object sender, EventArgs e)
        {
           
        {
            Button btn = (Button)sender;
            numero1 = double.Parse(txtPantalla.Text);
            operacion = btn.Text;
            txtPantalla.Clear();
        }

    }

        private void btnIgual_Click(object sender, EventArgs e)
        {
           
        {
            double numero2 = double.Parse(txtPantalla.Text);
            double resultado = 0;

            if (operacion == "+")
                resultado = numero1 + numero2;
            else if (operacion == "-")
                resultado = numero1 - numero2;
            else if (operacion == "*")
                resultado = numero1 * numero2;
            else if (operacion == "/")
                resultado = numero1 / numero2;

            txtPantalla.Text = resultado.ToString();
        }

    }
}
}
