using System.Linq;

namespace WinFormsCalculoIMC
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void BTNVerificar_Click(object sender, EventArgs e)
        {
            if (TXTPeso.Text.Contains("."))
            {
                TXTPeso.Text = TXTPeso.Text.Replace(".", ",");
            }
            double peso = Convert.ToDouble(TXTPeso.Text);

            if (TXTAltura.Text.Contains("."))
            {
                TXTAltura.Text = TXTAltura.Text.Replace(".", ",");
            }
            double altura = Convert.ToDouble(TXTAltura.Text);



            double IMC = Math.Round(peso / (altura * altura), 2);

            LBLRes.Text = IMC.ToString();

            if (IMC < 18.49)
            {
                MessageBox.Show("Você está abaixo do peso");
            }
            else if (IMC > 18.5 && IMC < 24.99)
            {
                MessageBox.Show("Você esta com peso dentro da normalidade");
            }
            else if (IMC > 25 && IMC < 29.99)
            {
                MessageBox.Show("Você esta acima do peso");
            }
            else if (IMC > 30 && IMC < 34.99)
            {
                MessageBox.Show("atenção você esta com Obesidade Grou 1.");
            }
            else if (IMC > 35 && IMC < 39.99)
            {
                MessageBox.Show("atenção você esta com Obesidade Grou 2 (severa).");
            }
            else if (IMC > 40)
            {
                MessageBox.Show("atenção você esta com Obesidade Grou 3 (morbida).");
            }
        }

        private void BTNLimpar_Click(object sender, EventArgs e)
        {
            TXTAltura.Text = "";
            TXTPeso.Text = "";
            LBLRes.Text = "";
        }

        private void BTNSair_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
