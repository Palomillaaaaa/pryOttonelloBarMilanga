using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace pryOttonelloBarMilanga
{
    public partial class frmBarMilanga : Form
    {
        public frmBarMilanga()
        {
            InitializeComponent();
        }

        // Variables globales
        int i = 0; // Se utiliza para recorrer las filas
        int j = 0; // Se utiliza para recorrer las columnas
        decimal total = 0;

        private void label1_Click(object sender, EventArgs e)
        {
        }

        private void frmBarMilanga_Load(object sender, EventArgs e)
        {
            
            dvgDatos.Rows.Add("Julio", 0, 0, 0, 0);
            dvgDatos.Rows.Add("Esteban", 0, 0, 0, 0);
            dvgDatos.Rows.Add("Javier", 0, 0, 0, 0);
            dvgDatos.Rows.Add("Gonzalo", 0, 0, 0, 0);
            dvgDatos.Rows.Add("Alberto", 0, 0, 0, 0);
        }

        private void btnValidarDatos_Click(object sender, EventArgs e)
        {
            bool datosValidos = true;
            i = 0;

            while (i < 5) // Cambio: eran 5 filas (0-4), no 4
            {
                j = 1;
                while (j < 5)
                {
                    string valorCelda = dvgDatos.Rows[i].Cells[j].Value.ToString();

                    // Verificar si el valor contiene alguna letra
                    bool contieneLetras = valorCelda.Any(c => Char.IsLetter(c));

                    if (contieneLetras)
                    {
                        MessageBox.Show("La celda debe contener números");
                        datosValidos = false;
                        break;
                    }
                    else
                    {
                        // Verificar si el número es negativo
                        decimal valor = Convert.ToDecimal(dvgDatos.Rows[i].Cells[j].Value);
                        if (valor < 0)
                        {
                            MessageBox.Show("Los valores no pueden ser negativos");
                            datosValidos = false;
                            break;
                        }
                    }
                    j++;
                }

                if (!datosValidos)
                    break;

                i++;
            }

            if (datosValidos)
            {
                MessageBox.Show("Los datos se han validado correctamente");
                btnTotales.Enabled = true;
                btnMozodelDia.Enabled = true;
            }
        }

        private void btnTotales_Click(object sender, EventArgs e)
        {
            //Primero limpio los días anteriores, antes del hacer el calculo
            total = 0;
            i= 0;
            while (i < 4) 
            {
                j = 1;
                while (j < 5) 
                {
                    total= total + Convert.ToDecimal(dvgDatos.Rows[i].Cells[j].Value);
                    j++;
                }
                i++;  
            
            }
            MessageBox.Show("El total de ventas del día de hoy fueron:" + total);
            lblTotalGeneral.Text = total.ToString();    
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}