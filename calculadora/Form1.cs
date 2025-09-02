using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace calculadora
{
    public partial class Form1: Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        //variables
        string operador = "";
        double nun1 = 0;
        double nun2 = 0;
        double memoria = 0;
        double num3 = 0;
      
       
        private void Form1_Load(object sender, EventArgs e)
        {
          
        }

        private void txtborrar_Click(object sender, EventArgs e)
        {
            if (txtpantalla.Text.Length == 1) txtpantalla.Text = "0";
            else txtpantalla.Text = txtpantalla.Text.Substring(0, txtpantalla.Text.Length - 1);
        }

        private void txtlimpiar_Click(object sender, EventArgs e)
        {
            txtpantalla.Text = "0";
            nun1 = 0;
            nun2 = 0;
            num3 = 0;
            operador = "";
        }

        private void Btn1_Click(object sender, EventArgs e)
        {
            if(txtpantalla.Text == Math.PI.ToString() || txtpantalla.Text == Math.E.ToString())
            {
                txtpantalla.Text = "1";
            }
            else
            {
                if (txtpantalla.Text == "0") txtpantalla.Text = "";
                txtpantalla.Text = txtpantalla.Text + "1";
            }
            
        }

        private void Btn2_Click(object sender, EventArgs e)
        {
            if (txtpantalla.Text == Math.PI.ToString() || txtpantalla.Text == Math.E.ToString())
            {
                txtpantalla.Text = "2";
            }
            else
            {
                if (txtpantalla.Text == "0") txtpantalla.Text = "";
                txtpantalla.Text = txtpantalla.Text + "2";
            }
        }

        private void Btn3_Click(object sender, EventArgs e)
        {
            if (txtpantalla.Text == Math.PI.ToString() || txtpantalla.Text == Math.E.ToString())
            {
                txtpantalla.Text = "3";
            }
            else
            {
                if (txtpantalla.Text == "0") txtpantalla.Text = "";
                txtpantalla.Text = txtpantalla.Text + "3";
            }
        }

        private void Btn4_Click(object sender, EventArgs e)
        {
            if(txtpantalla.Text == Math.PI.ToString() || txtpantalla.Text == Math.E.ToString())
            {
                txtpantalla.Text = "4";
            }
            else
            {
                if (txtpantalla.Text == "0") txtpantalla.Text = "";
                txtpantalla.Text = txtpantalla.Text + "4";
            }
        }

        private void Btn5_Click(object sender, EventArgs e)
        {
            if(txtpantalla.Text == Math.PI.ToString() || txtpantalla.Text == Math.E.ToString())
            {
                txtpantalla.Text = "5";
            }
            else
            {
                if (txtpantalla.Text == "0") txtpantalla.Text = "";
                txtpantalla.Text = txtpantalla.Text + "5";
            }
        }

        private void Btn6_Click(object sender, EventArgs e)
        {
            if(txtpantalla.Text == Math.PI.ToString() || txtpantalla.Text == Math.E.ToString())
            {
                txtpantalla.Text = "6";
            }
            else
            {
                if (txtpantalla.Text == "0") txtpantalla.Text = "";
                txtpantalla.Text = txtpantalla.Text + "6";
            }
        }
        private void Btn7_Click(object sender, EventArgs e)
        {
            if(txtpantalla.Text == Math.PI.ToString() || txtpantalla.Text == Math.E.ToString())
            {
                txtpantalla.Text = "7";
            }
            else
            {
                if (txtpantalla.Text == "0") txtpantalla.Text = "";
                txtpantalla.Text = txtpantalla.Text + "7";
            }
        }
        private void Btn8_Click(object sender, EventArgs e)
        {
            if(txtpantalla.Text == Math.PI.ToString() || txtpantalla.Text == Math.E.ToString())
            {
                txtpantalla.Text = "8";
            }
            else
            {
                if (txtpantalla.Text == "0") txtpantalla.Text = "";
                txtpantalla.Text = txtpantalla.Text + "8";
            }
        }
        private void Btn9_Click(object sender, EventArgs e)
        {
            if(txtpantalla.Text == Math.PI.ToString() || txtpantalla.Text == Math.E.ToString())
            {
                txtpantalla.Text = "9";
            }
            else
            {
                if (txtpantalla.Text == "0") txtpantalla.Text = "";
                txtpantalla.Text = txtpantalla.Text + "9";
            }
        }
        private void Btn0_Click(object sender, EventArgs e)
        {
            if(txtpantalla.Text == Math.PI.ToString() || txtpantalla.Text == Math.E.ToString())
            {
                txtpantalla.Text = "0";
            }
            else
            {

                txtpantalla.Text = txtpantalla.Text + "0";
            }
        }

        private void Btnpunto_Click(object sender, EventArgs e)
        {
            txtpantalla.Text = txtpantalla.Text + ".";
        }

        private void btnsuma_Click(object sender, EventArgs e)
        {
            operador = "+";
            nun1 = Convert.ToDouble(txtpantalla.Text);
            txtpantalla.Text = "0";

        }

        private void Btnresta_Click(object sender, EventArgs e)
        {
            operador = "-";
            nun1 = Convert.ToDouble(txtpantalla.Text);
            txtpantalla.Text = "0";
        }

        private void Btnmultiplicacion_Click(object sender, EventArgs e)
        {
            operador = "*";
            nun1 = Convert.ToDouble(txtpantalla.Text);
            txtpantalla.Text = "0";
        }
        private void button4_Click(object sender, EventArgs e)
        {
            operador = "/";
            nun1 = Convert.ToDouble(txtpantalla.Text);
            txtpantalla.Text = "0";
        }

        private void Btnigual_Click(object sender, EventArgs e)
        {
            nun2 = Convert.ToDouble(txtpantalla.Text);

            switch (operador)
            {
                case "+":
                    txtpantalla.Text = $"{nun1 + nun2}";
                    break;

                case "-":
                    txtpantalla.Text = $"{nun1 - nun2}";
                    break;

                case "*":
                    txtpantalla.Text = $"{nun1 * nun2}";
                    break;

                case "/":
                    txtpantalla.Text = $"{nun1 / nun2}";
                    break;
            }

        }

                private void btMa_Click(object sender, EventArgs e)//m+
        {
            if (double.TryParse(txtpantalla.Text, out double valor))
            {
                memoria += valor;
                MessageBox.Show("M+ -> Se guardó en memoria. Memoria = " + memoria);
            }
        }

        private void btMe_Click(object sender, EventArgs e) // M-
        {
            if (double.TryParse(txtpantalla.Text, out double valor))
            {
                memoria -= valor;
                MessageBox.Show("M- -> Se restó en memoria. Memoria = " + memoria);
            }
        }

        private void btMc_Click(object sender, EventArgs e) // MC
        {
            memoria = 0;
            MessageBox.Show("MC -> Memoria borrada");
        }

        private void button5_Click(object sender, EventArgs e) // MR
        {
            txtpantalla.Text = memoria.ToString();
            MessageBox.Show("MR -> Recuperado de memoria: " + memoria);
        
    }

        private void Btmsumarmemoria_Click(object sender, EventArgs e)
        {
            if (double.TryParse(txtpantalla.Text, out double valor))
            {
                memoria += valor;
                MessageBox.Show("M+ -> Se guardó en memoria. Memoria = " + memoria);
            }
        }

        private void Btnrestarmemoria_Click(object sender, EventArgs e)//M
        {
            if (double.TryParse(txtpantalla.Text, out double valor))
            {
                memoria -= valor;
                MessageBox.Show("M- -> Se restó en memoria. Memoria = " + memoria);
            }
        }

        private void Btnborrarmemoria_Click(object sender, EventArgs e)
        {
            memoria = 0;
            MessageBox.Show("MC -> Memoria borrada");
        }

        private void Btmmostrar_Click(object sender, EventArgs e)
        {
            txtpantalla.Text = memoria.ToString();
            MessageBox.Show("MR -> Recuperado de memoria: " + memoria);
        }

        private void Btnn_Click(object sender, EventArgs e)//π
        {
            //memoria = 0;
            txtpantalla.Text = Math.PI.ToString();
            //MessageBox.Show("n -> - cantidad indefinida o un contador");

        }

        private void Btnlog_Click(object sender, EventArgs e)//log
        {
           // memoria = 0;
           num3 = Convert.ToDouble(txtpantalla.Text);
            num3 = Math.Log(num3, 10);
            txtpantalla.Text = num3.ToString();
            //MessageBox.Show("log -> representa el log de X");
        }

        private void Btnexponente_Click(object sender, EventArgs e)//^
        {
            //memoria = 0;
            num3 = Convert.ToDouble(txtpantalla.Text);
            txtpantalla.Text = Math.Pow(num3, 2).ToString();
           // MessageBox.Show("^ -> potencia ");
        }

        private void Btnrais_Click(object sender, EventArgs e)//√
        {
            // memoria = 0;
            num3 = Convert.ToDouble(txtpantalla.Text);
            txtpantalla.Text = Math.Sqrt(num3).ToString();
            //  MessageBox.Show("√ -> Raiz cuadrada");
        }

        private void BtnSIN_Click(object sender, EventArgs e)//sin
        {
            // memoria = 0
        {
                num3 = Convert.ToDouble(txtpantalla.Text);
                txtpantalla.Text = Math.Sin(num3).ToString();

            }
            //MessageBox.Show("SIN -> representa seno en triangulo");
        }

        private void BtnCOS_Click(object sender, EventArgs e)//cos
        {
            //memoria = 0;
            num3 = Convert.ToDouble(txtpantalla.Text);
            txtpantalla.Text = Math.Cos(num3).ToString();
            //MessageBox.Show("COS -> representa coseno en trigonometria");
        }

        private void BtnTan_Click(object sender, EventArgs e)//tan
        {
            // memoria = 0;
            num3 = Convert.ToDouble(txtpantalla.Text);
            txtpantalla.Text = Math.Tan(num3).ToString();


            // MessageBox.Show("TAN -> representa la funcion tangente ");
        }

        private void BtnbacksS_Click(object sender, EventArgs e)//E
        {
            // memoria = 0;
            txtpantalla.Text = Math.E.ToString();
            // MessageBox.Show("E-> borra lo tan");
        }
    }
    }
    

