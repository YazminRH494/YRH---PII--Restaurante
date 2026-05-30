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
    public partial class frmOrdendePedido : Form
    {
        int Folio = 1;
        public frmOrdendePedido()
        {
            InitializeComponent();
        }

        private void frmOrdendePedido_Load(object sender, EventArgs e)
        {
            textOrdFolio.Text = Folio.ToString("0000");
        }

        private void butOrdNuevo_Click(object sender, EventArgs e)
        {
            Folio++;

            textOrdFolio.Text = Folio.ToString("0000");

            datOrdDetalles.Rows.Clear();

            textOrdTotal.Clear();
        }

        private void datOrdDetalles_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            double precio = 120;
            int cantidad = Convert.ToInt32(numCantidad.Value);

            double importe = precio * cantidad;

            datOrdDetalles.Rows.Add(
                Clave.ToString(),
                Producto,
                cantidad,
                precio,
                importe);
        }
    }
}
