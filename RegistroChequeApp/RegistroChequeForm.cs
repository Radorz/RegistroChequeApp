using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RegistroChequeApp
{
    public partial class RegistroChequeForm : Form
    {
        public RegistroChequeForm()
        {
            InitializeComponent();
        }

        private void RegistroChequeForm_Load(object sender, EventArgs e)
        {

        }
        private void btnVerFactura_Click(object sender, EventArgs e)
        {
            string cedula = txtCedula.Text.Trim();

            if (!string.IsNullOrEmpty(cedula))
            {
                string appBPath = Path.Combine(Application.StartupPath, @"..\..\..\..\ConsultaFacturaApp\bin\Debug\net8.0-windows\ConsultaFacturaApp.exe");
                Process.Start(appBPath, cedula);
            }
            else
            {
                MessageBox.Show("Por favor ingrese la cédula del cliente.");
            }
        }

        private void RegistroChequeForm_Load_1(object sender, EventArgs e)
        {

        }
    }
}
