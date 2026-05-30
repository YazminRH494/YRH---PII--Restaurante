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
    public partial class frmProductos : Form

    {
        int Clave = 1;
        public frmProductos()
        {
            InitializeComponent();
        }

        private void frmProductos_Load(object sender, EventArgs e)
        {
            textProClave.Text = Clave.ToString("000");
        }

        private void mnuProNuevo_Click(object sender, EventArgs e)
        {
            Clave++;

            textProClave.Text = Clave.ToString("000");

            textProNombre.Clear();
            textProDescripcion.Clear();
            textProPrecio.Clear();

            nudTiempo.Value = 0;
        }
    }
}
