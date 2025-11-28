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
    public partial class FormCajero : Form
    {
        double balance = 5000; // balance inicial
        public FormCajero()
        {
            InitializeComponent();

            txtMontoDisponible.Text = balance.ToString();

            // ← Agregar items ANTES de seleccionar índice
            cmbCuenta.Items.Add("Cuenta Ahorro");
            cmbCuenta.Items.Add("Cuenta Crédito");
            cmbCuenta.Items.Add("Cuenta Débito");

            cmbCuenta.SelectedIndex = 0;
        }

        private void btnRetirar_Click(object sender, EventArgs e)
        {
            double monto = 0;

            if (!double.TryParse(txtRetirar.Text, out monto) || monto <= 0)
            {
                MessageBox.Show("Monto inválido.");
                return;
            }

            if (monto > balance)
            {
                MessageBox.Show("Fondos insuficientes.");
                return;
            }

            double balanceAntes = balance;
            balance -= monto;
            txtMontoDisponible.Text = balance.ToString();

            string codigo = Guid.NewGuid().ToString().Substring(0, 8).ToUpper();

            // Guardar historial
            string linea = $"Cuenta:{cmbCuenta.Text} | Monto:{monto} | Antes:{balanceAntes} | Después:{balance} | Fecha:{DateTime.Now} | Codigo:{codigo}";
            File.AppendAllText("historial.txt", linea + Environment.NewLine);

            // Enviar al resumen
            FormResumen resumen = new FormResumen(cmbCuenta.Text, monto.ToString(), balanceAntes.ToString(),
                balance.ToString(), DateTime.Now.ToString(), codigo);

            resumen.ShowDialog();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnHistorial_Click(object sender, EventArgs e)
        {
            FormHistorial h = new FormHistorial();
            h.ShowDialog();
        }

        private void FormCajero_Load(object sender, EventArgs e)
        {

        }
    }
}
