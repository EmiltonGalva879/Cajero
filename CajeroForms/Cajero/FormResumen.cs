using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Cajero
{
    public partial class FormResumen : Form
    {
        public FormResumen(string cuenta, string monto, string antes, string despues, string fecha, string codigo)
            {
            InitializeComponent();

            txtCuenta.Text = cuenta;
            txtMontoRetirado.Text = monto;
            txtBalanceAntes.Text = antes;
            txtBalanceDespues.Text = despues;
            txtFecha.Text = fecha;
            txtOperación.Text = codigo;
        }


        private void btnAceptar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
