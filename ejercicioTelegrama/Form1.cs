using System;
using System.Windows.Forms;

namespace Prueba2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnCalcularPrecio_Click(object sender, EventArgs e)
        {
            string textoTelegrama;
            char tipoTelegrama = 'o';
            int numPalabras = 0;
            double coste;

            // Leo el telegrama
            textoTelegrama = txtTelegrama.Text;

            // Compruebo si el telegrama está vacío
            if (string.IsNullOrWhiteSpace(textoTelegrama))
            {
                MessageBox.Show("Introduce un telegrama");
                txtPrecio.Clear();
                return;
            }

            // Telegrama urgente?
            if (chkUrgente.Checked)
            {
                tipoTelegrama = 'u';
            }

            // Obtengo el número de palabras
            textoTelegrama = textoTelegrama.Trim();

            if (textoTelegrama.Length > 0)
            {
                numPalabras = textoTelegrama.Split(
                    new char[] { ' ', '\t', '\n', '\r' },
                    StringSplitOptions.RemoveEmptyEntries
                ).Length;
            }

            // Si el telegrama es ordinario
            if (tipoTelegrama == 'o')
            {
                if (numPalabras <= 10)
                {
                    coste = 2.5;
                }
                else
                {
                    coste = 2.5 + 0.5 * (numPalabras - 10);
                }
            }
            else
            {
                // Si el telegrama es urgente
                if (tipoTelegrama == 'u')
                {
                    if (numPalabras <= 10)
                    {
                        coste = 5;
                    }
                    else
                    {
                        coste = 5 + 0.75 * (numPalabras - 10);
                    }
                }
                else
                {
                    coste = 0;
                }
            }

            txtPrecio.Text = coste.ToString() + " euros";
        }
    }
}