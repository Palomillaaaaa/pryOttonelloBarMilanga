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
        int i = 0; //Se utiliza para recorrer las filas
        int j = 0; //Se utiliza para recorrer las columnas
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

        //Validar los datos de la Grilla

        i = 0;
        while (int <)
    }

}
