using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _3NLIDTS_IsaacMolina_03cs
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            //if (!string.IsNullOrEmpty(txtCelcius.Text))
            if(txtCelcius.Text!=""||txtFahrenheit.Text !=""||txtKelvin.Text!="")
            {
                MessageBox.Show("Calculando");
                if (!string.IsNullOrEmpty(txtCelcius.Text))
                {

                    float Ce = float.Parse(txtCelcius.Text);
                    float Fa2 = (Ce * 9f / 5F) + 32;
                    txtFahrenheit.Text = Fa2.ToString();
                    float Ke = Ce + 273;
                    txtKelvin.Text = Ke.ToString();
                }
                else if (!string.IsNullOrEmpty(txtFahrenheit.Text))
                {
                    float Fa = float.Parse(txtFahrenheit.Text);
                    float Ce2 = (Fa - 32) * 5.0f / 9.0f;
                    txtCelcius.Text = Ce2.ToString();
                    float Ke2 = Ce2 + 273;
                    txtKelvin.Text = Ke2.ToString();
                }
                else if(!string.IsNullOrEmpty(txtKelvin.Text))
                {
                    float Ke= float.Parse(txtKelvin.Text);
                    float Ce3 = Ke - 273;
                    txtCelcius.Text = Ce3.ToString();
                    float Fa2 = (Ce3 * 9f / 5F) + 32;
                    txtFahrenheit.Text = Fa2.ToString();
                }

            }
            else
            {
            MessageBox.Show("Ingreso valores para el calculo de temperatura");
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Presionaste el boton de Limpiar");
            txtCelcius.Text="";
            txtFahrenheit.Text="";
            txtKelvin.Text="";
            /*txtCelcius.Clear();
            txtFahrenheit.Clear();
            txtKelvin.Clear();*/
        }
    }
}
