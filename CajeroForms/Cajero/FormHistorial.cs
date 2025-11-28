using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Cajero
{
    public partial class FormHistorial : Form
    {
        public FormHistorial()
        {
            InitializeComponent();

            if (File.Exists("historial.txt"))
            {
                txtHistorial.Text = File.ReadAllText("historial.txt");
            }
            else
            {
                txtHistorial.Text = "No existe historial.";
            }
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
