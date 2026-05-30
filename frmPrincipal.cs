using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace YRH___PII__Restaurante
{
    public partial class frmPrincipal : Form
    {
        public frmPrincipal()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void mnuCatProductos_Click(object sender, EventArgs e)
        {
            frmProductos frm = new frmProductos();
            frm.ShowDialog();
        }

        private void mnuCatPacientes_Click(object sender, EventArgs e)
        {
            frmPacientes frm = new frmPacientes();
            frm.ShowDialog();
        }

        private void mnuProOrdendePedido_Click(object sender, EventArgs e)
        {
            frmOrdendePedido frm = new frmOrdendePedido();
            frm.ShowDialog();
        }

        private void mnuAyuAcercaDe_Click(object sender, EventArgs e)
        {
            MessageBox.Show("YRH - PII - Restaurante\n\nDesarrollado por:Yazmin Rodriguez Hernandez\nVersión: 1.0\n\nEste software es una aplicación de ejemplo para la gestión de un restaurante.", "Acerca de", MessageBoxButtons.OK, MessageBoxIcon.Information);

        }

        private void mnuCatSalir_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void frmPrincipal_FormClosing(object sender, FormClosingEventArgs e)
        {
            DialogResult respuesta = MessageBox.Show(
             "¿Desea salir de la aplicación?",
             "Confirmar salida",
              MessageBoxButtons.YesNo,
              MessageBoxIcon.Question);

            if (respuesta == DialogResult.No)
            {
                e.Cancel = true;
            }
        }
    }
}
