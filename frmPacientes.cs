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
    public partial class frmPacientes : Form
    {
        int Clave = 1;
        public frmPacientes()
        {
            InitializeComponent();
        }

        private void textMesClave_TextChanged(object sender, EventArgs e)
        {
            textMesClave.Text = Clave.ToString("000");
        }
    }
}
