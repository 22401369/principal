using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TextBox;

namespace sistemas_financeiros
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btn_calcular_Click(object sender, EventArgs e  )
        {
            int valorBase = int.Parse(txt_valor_base.Text);
            double valor , resultado , valorFinal ;
            
                 switch (valorBase)


            {
                case '1':
                   valorBase = (int) 1.000;

                    valor = valorBase + 0.03;
                    resultado = valorBase + 0.03;
                MessageBox.Show("Correção monetária é: " + resultado);
                    break;

                case '2':
                    valorBase = (int) 800.00;
                     double v = valorBase - 0.7;
                     resultado = valorFinal;

                MessageBox.Show("Desconto promocional é:" + resultado);

                    break;

            }

                 

          




            
            
            
        }
    }
   }
