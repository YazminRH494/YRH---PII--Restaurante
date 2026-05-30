namespace YRH___PII__Restaurante
{
    partial class frmOrdendePedido
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.panel1 = new System.Windows.Forms.Panel();
            this.mnuOrdFolio = new System.Windows.Forms.TextBox();
            this.mnuOrdFecha = new System.Windows.Forms.TextBox();
            this.mnuOrdMesero = new System.Windows.Forms.TextBox();
            this.mnuOrdMesa = new System.Windows.Forms.TextBox();
            this.mnuOrdPersonas = new System.Windows.Forms.TextBox();
            this.textOrdFolio = new System.Windows.Forms.TextBox();
            this.dateOrdFecha = new System.Windows.Forms.DateTimePicker();
            this.comOrdMesero = new System.Windows.Forms.ComboBox();
            this.numOrdMesa = new System.Windows.Forms.NumericUpDown();
            this.numOrdPersonas = new System.Windows.Forms.NumericUpDown();
            this.panel2 = new System.Windows.Forms.Panel();
            this.panel3 = new System.Windows.Forms.Panel();
            this.mnuOrdProducto = new System.Windows.Forms.TextBox();
            this.mnuOrdNombreP = new System.Windows.Forms.TextBox();
            this.mnuOrdCantidad = new System.Windows.Forms.TextBox();
            this.butAgregarP = new System.Windows.Forms.Button();
            this.comboBox1 = new System.Windows.Forms.ComboBox();
            this.textBox4 = new System.Windows.Forms.TextBox();
            this.numCantidad = new System.Windows.Forms.NumericUpDown();
            this.datOrdDetalles = new System.Windows.Forms.DataGridView();
            this.Clave = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Producto = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Cantidad = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Precio = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Importe = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.panel4 = new System.Windows.Forms.Panel();
            this.mnuOrdTotal = new System.Windows.Forms.TextBox();
            this.textOrdTotal = new System.Windows.Forms.TextBox();
            this.panel5 = new System.Windows.Forms.Panel();
            this.butOrdNuevo = new System.Windows.Forms.Button();
            this.butOrdGuardar = new System.Windows.Forms.Button();
            this.butOrdSalir = new System.Windows.Forms.Button();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numOrdMesa)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numOrdPersonas)).BeginInit();
            this.panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numCantidad)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.datOrdDetalles)).BeginInit();
            this.panel4.SuspendLayout();
            this.panel5.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.panel2);
            this.panel1.Controls.Add(this.numOrdPersonas);
            this.panel1.Controls.Add(this.numOrdMesa);
            this.panel1.Controls.Add(this.comOrdMesero);
            this.panel1.Controls.Add(this.dateOrdFecha);
            this.panel1.Controls.Add(this.textOrdFolio);
            this.panel1.Controls.Add(this.mnuOrdPersonas);
            this.panel1.Controls.Add(this.mnuOrdMesa);
            this.panel1.Controls.Add(this.mnuOrdMesero);
            this.panel1.Controls.Add(this.mnuOrdFecha);
            this.panel1.Controls.Add(this.mnuOrdFolio);
            this.panel1.Location = new System.Drawing.Point(-1, -1);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(804, 177);
            this.panel1.TabIndex = 0;
            // 
            // mnuOrdFolio
            // 
            this.mnuOrdFolio.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.mnuOrdFolio.Location = new System.Drawing.Point(13, 13);
            this.mnuOrdFolio.Name = "mnuOrdFolio";
            this.mnuOrdFolio.ReadOnly = true;
            this.mnuOrdFolio.Size = new System.Drawing.Size(100, 15);
            this.mnuOrdFolio.TabIndex = 0;
            this.mnuOrdFolio.Text = "Folio";
            // 
            // mnuOrdFecha
            // 
            this.mnuOrdFecha.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.mnuOrdFecha.Location = new System.Drawing.Point(13, 74);
            this.mnuOrdFecha.Name = "mnuOrdFecha";
            this.mnuOrdFecha.ReadOnly = true;
            this.mnuOrdFecha.Size = new System.Drawing.Size(100, 15);
            this.mnuOrdFecha.TabIndex = 1;
            this.mnuOrdFecha.Text = "Fecha";
            // 
            // mnuOrdMesero
            // 
            this.mnuOrdMesero.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.mnuOrdMesero.Location = new System.Drawing.Point(13, 136);
            this.mnuOrdMesero.Name = "mnuOrdMesero";
            this.mnuOrdMesero.ReadOnly = true;
            this.mnuOrdMesero.Size = new System.Drawing.Size(100, 15);
            this.mnuOrdMesero.TabIndex = 2;
            this.mnuOrdMesero.Text = "Mesero";
            // 
            // mnuOrdMesa
            // 
            this.mnuOrdMesa.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.mnuOrdMesa.Location = new System.Drawing.Point(381, 13);
            this.mnuOrdMesa.Name = "mnuOrdMesa";
            this.mnuOrdMesa.ReadOnly = true;
            this.mnuOrdMesa.Size = new System.Drawing.Size(100, 15);
            this.mnuOrdMesa.TabIndex = 3;
            this.mnuOrdMesa.Text = "Mesa";
            // 
            // mnuOrdPersonas
            // 
            this.mnuOrdPersonas.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.mnuOrdPersonas.Location = new System.Drawing.Point(381, 74);
            this.mnuOrdPersonas.Name = "mnuOrdPersonas";
            this.mnuOrdPersonas.ReadOnly = true;
            this.mnuOrdPersonas.Size = new System.Drawing.Size(139, 15);
            this.mnuOrdPersonas.TabIndex = 4;
            this.mnuOrdPersonas.Text = "Numero de personas";
            // 
            // textOrdFolio
            // 
            this.textOrdFolio.Location = new System.Drawing.Point(106, 10);
            this.textOrdFolio.Name = "textOrdFolio";
            this.textOrdFolio.Size = new System.Drawing.Size(100, 22);
            this.textOrdFolio.TabIndex = 5;
            // 
            // dateOrdFecha
            // 
            this.dateOrdFecha.Location = new System.Drawing.Point(106, 69);
            this.dateOrdFecha.Name = "dateOrdFecha";
            this.dateOrdFecha.Size = new System.Drawing.Size(200, 22);
            this.dateOrdFecha.TabIndex = 6;
            // 
            // comOrdMesero
            // 
            this.comOrdMesero.FormattingEnabled = true;
            this.comOrdMesero.Location = new System.Drawing.Point(106, 127);
            this.comOrdMesero.Name = "comOrdMesero";
            this.comOrdMesero.Size = new System.Drawing.Size(121, 24);
            this.comOrdMesero.TabIndex = 7;
            // 
            // numOrdMesa
            // 
            this.numOrdMesa.Location = new System.Drawing.Point(460, 13);
            this.numOrdMesa.Name = "numOrdMesa";
            this.numOrdMesa.Size = new System.Drawing.Size(120, 22);
            this.numOrdMesa.TabIndex = 8;
            // 
            // numOrdPersonas
            // 
            this.numOrdPersonas.Location = new System.Drawing.Point(551, 72);
            this.numOrdPersonas.Name = "numOrdPersonas";
            this.numOrdPersonas.Size = new System.Drawing.Size(120, 22);
            this.numOrdPersonas.TabIndex = 9;
            // 
            // panel2
            // 
            this.panel2.Location = new System.Drawing.Point(0, 183);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(802, 134);
            this.panel2.TabIndex = 1;
            // 
            // panel3
            // 
            this.panel3.Controls.Add(this.numCantidad);
            this.panel3.Controls.Add(this.textBox4);
            this.panel3.Controls.Add(this.comboBox1);
            this.panel3.Controls.Add(this.butAgregarP);
            this.panel3.Controls.Add(this.mnuOrdCantidad);
            this.panel3.Controls.Add(this.mnuOrdNombreP);
            this.panel3.Controls.Add(this.mnuOrdProducto);
            this.panel3.Location = new System.Drawing.Point(-1, 182);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(804, 100);
            this.panel3.TabIndex = 1;
            // 
            // mnuOrdProducto
            // 
            this.mnuOrdProducto.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.mnuOrdProducto.Location = new System.Drawing.Point(13, 12);
            this.mnuOrdProducto.Name = "mnuOrdProducto";
            this.mnuOrdProducto.ReadOnly = true;
            this.mnuOrdProducto.Size = new System.Drawing.Size(100, 15);
            this.mnuOrdProducto.TabIndex = 0;
            this.mnuOrdProducto.Text = "Producto";
            // 
            // mnuOrdNombreP
            // 
            this.mnuOrdNombreP.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.mnuOrdNombreP.Location = new System.Drawing.Point(13, 60);
            this.mnuOrdNombreP.Name = "mnuOrdNombreP";
            this.mnuOrdNombreP.ReadOnly = true;
            this.mnuOrdNombreP.Size = new System.Drawing.Size(134, 15);
            this.mnuOrdNombreP.TabIndex = 1;
            this.mnuOrdNombreP.Text = "Nombre del Producto";
            // 
            // mnuOrdCantidad
            // 
            this.mnuOrdCantidad.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.mnuOrdCantidad.Location = new System.Drawing.Point(381, 12);
            this.mnuOrdCantidad.Name = "mnuOrdCantidad";
            this.mnuOrdCantidad.ReadOnly = true;
            this.mnuOrdCantidad.Size = new System.Drawing.Size(100, 15);
            this.mnuOrdCantidad.TabIndex = 2;
            this.mnuOrdCantidad.Text = "Cantidad";
            // 
            // butAgregarP
            // 
            this.butAgregarP.Location = new System.Drawing.Point(660, 51);
            this.butAgregarP.Name = "butAgregarP";
            this.butAgregarP.Size = new System.Drawing.Size(139, 30);
            this.butAgregarP.TabIndex = 3;
            this.butAgregarP.Text = "Agregar producto";
            this.butAgregarP.UseVisualStyleBackColor = true;
            // 
            // comboBox1
            // 
            this.comboBox1.FormattingEnabled = true;
            this.comboBox1.Location = new System.Drawing.Point(147, 12);
            this.comboBox1.Name = "comboBox1";
            this.comboBox1.Size = new System.Drawing.Size(121, 24);
            this.comboBox1.TabIndex = 4;
            // 
            // textBox4
            // 
            this.textBox4.Location = new System.Drawing.Point(153, 59);
            this.textBox4.Name = "textBox4";
            this.textBox4.Size = new System.Drawing.Size(100, 22);
            this.textBox4.TabIndex = 5;
            // 
            // numCantidad
            // 
            this.numCantidad.Location = new System.Drawing.Point(517, 14);
            this.numCantidad.Name = "numCantidad";
            this.numCantidad.Size = new System.Drawing.Size(120, 22);
            this.numCantidad.TabIndex = 6;
            // 
            // datOrdDetalles
            // 
            this.datOrdDetalles.AllowUserToAddRows = false;
            this.datOrdDetalles.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.datOrdDetalles.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.datOrdDetalles.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Clave,
            this.Producto,
            this.Cantidad,
            this.Precio,
            this.Importe});
            this.datOrdDetalles.Location = new System.Drawing.Point(2, 288);
            this.datOrdDetalles.Name = "datOrdDetalles";
            this.datOrdDetalles.ReadOnly = true;
            this.datOrdDetalles.RowHeadersWidth = 51;
            this.datOrdDetalles.RowTemplate.Height = 30;
            this.datOrdDetalles.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.datOrdDetalles.Size = new System.Drawing.Size(796, 61);
            this.datOrdDetalles.TabIndex = 2;
            this.datOrdDetalles.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.datOrdDetalles_CellContentClick);
            // 
            // Clave
            // 
            this.Clave.HeaderText = "Clave";
            this.Clave.MinimumWidth = 6;
            this.Clave.Name = "Clave";
            this.Clave.ReadOnly = true;
            // 
            // Producto
            // 
            this.Producto.HeaderText = "Producto";
            this.Producto.MinimumWidth = 6;
            this.Producto.Name = "Producto";
            this.Producto.ReadOnly = true;
            // 
            // Cantidad
            // 
            this.Cantidad.HeaderText = "Cantidad";
            this.Cantidad.MinimumWidth = 6;
            this.Cantidad.Name = "Cantidad";
            this.Cantidad.ReadOnly = true;
            // 
            // Precio
            // 
            this.Precio.HeaderText = "Precio";
            this.Precio.MinimumWidth = 6;
            this.Precio.Name = "Precio";
            this.Precio.ReadOnly = true;
            // 
            // Importe
            // 
            this.Importe.HeaderText = "Importe";
            this.Importe.MinimumWidth = 6;
            this.Importe.Name = "Importe";
            this.Importe.ReadOnly = true;
            // 
            // panel4
            // 
            this.panel4.Controls.Add(this.textOrdTotal);
            this.panel4.Controls.Add(this.mnuOrdTotal);
            this.panel4.Location = new System.Drawing.Point(-1, 352);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(801, 40);
            this.panel4.TabIndex = 3;
            // 
            // mnuOrdTotal
            // 
            this.mnuOrdTotal.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.mnuOrdTotal.Location = new System.Drawing.Point(13, 12);
            this.mnuOrdTotal.Name = "mnuOrdTotal";
            this.mnuOrdTotal.ReadOnly = true;
            this.mnuOrdTotal.Size = new System.Drawing.Size(100, 15);
            this.mnuOrdTotal.TabIndex = 0;
            this.mnuOrdTotal.Text = "Total";
            // 
            // textOrdTotal
            // 
            this.textOrdTotal.Location = new System.Drawing.Point(83, 9);
            this.textOrdTotal.Name = "textOrdTotal";
            this.textOrdTotal.Size = new System.Drawing.Size(100, 22);
            this.textOrdTotal.TabIndex = 1;
            // 
            // panel5
            // 
            this.panel5.Controls.Add(this.butOrdSalir);
            this.panel5.Controls.Add(this.butOrdGuardar);
            this.panel5.Controls.Add(this.butOrdNuevo);
            this.panel5.Location = new System.Drawing.Point(0, 391);
            this.panel5.Name = "panel5";
            this.panel5.Size = new System.Drawing.Size(801, 67);
            this.panel5.TabIndex = 4;
            // 
            // butOrdNuevo
            // 
            this.butOrdNuevo.Location = new System.Drawing.Point(45, 24);
            this.butOrdNuevo.Name = "butOrdNuevo";
            this.butOrdNuevo.Size = new System.Drawing.Size(75, 23);
            this.butOrdNuevo.TabIndex = 0;
            this.butOrdNuevo.Text = "Nuevo";
            this.butOrdNuevo.UseVisualStyleBackColor = true;
            this.butOrdNuevo.Click += new System.EventHandler(this.butOrdNuevo_Click);
            // 
            // butOrdGuardar
            // 
            this.butOrdGuardar.Location = new System.Drawing.Point(146, 24);
            this.butOrdGuardar.Name = "butOrdGuardar";
            this.butOrdGuardar.Size = new System.Drawing.Size(75, 23);
            this.butOrdGuardar.TabIndex = 1;
            this.butOrdGuardar.Text = "Guardar";
            this.butOrdGuardar.UseVisualStyleBackColor = true;
            // 
            // butOrdSalir
            // 
            this.butOrdSalir.Location = new System.Drawing.Point(248, 24);
            this.butOrdSalir.Name = "butOrdSalir";
            this.butOrdSalir.Size = new System.Drawing.Size(75, 23);
            this.butOrdSalir.TabIndex = 2;
            this.butOrdSalir.Text = "Salir";
            this.butOrdSalir.UseVisualStyleBackColor = true;
            // 
            // frmOrdendePedido
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.panel5);
            this.Controls.Add(this.panel4);
            this.Controls.Add(this.datOrdDetalles);
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.panel1);
            this.Name = "frmOrdendePedido";
            this.Text = "Orden de Pedido";
            this.Load += new System.EventHandler(this.frmOrdendePedido_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numOrdMesa)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numOrdPersonas)).EndInit();
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numCantidad)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.datOrdDetalles)).EndInit();
            this.panel4.ResumeLayout(false);
            this.panel4.PerformLayout();
            this.panel5.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.TextBox mnuOrdPersonas;
        private System.Windows.Forms.TextBox mnuOrdMesa;
        private System.Windows.Forms.TextBox mnuOrdMesero;
        private System.Windows.Forms.TextBox mnuOrdFecha;
        private System.Windows.Forms.TextBox mnuOrdFolio;
        private System.Windows.Forms.DateTimePicker dateOrdFecha;
        private System.Windows.Forms.TextBox textOrdFolio;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.NumericUpDown numOrdPersonas;
        private System.Windows.Forms.NumericUpDown numOrdMesa;
        private System.Windows.Forms.ComboBox comOrdMesero;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.TextBox mnuOrdProducto;
        private System.Windows.Forms.NumericUpDown numCantidad;
        private System.Windows.Forms.TextBox textBox4;
        private System.Windows.Forms.ComboBox comboBox1;
        private System.Windows.Forms.Button butAgregarP;
        private System.Windows.Forms.TextBox mnuOrdCantidad;
        private System.Windows.Forms.TextBox mnuOrdNombreP;
        private System.Windows.Forms.DataGridView datOrdDetalles;
        private System.Windows.Forms.DataGridViewTextBoxColumn Clave;
        private System.Windows.Forms.DataGridViewTextBoxColumn Producto;
        private System.Windows.Forms.DataGridViewTextBoxColumn Cantidad;
        private System.Windows.Forms.DataGridViewTextBoxColumn Precio;
        private System.Windows.Forms.DataGridViewTextBoxColumn Importe;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.TextBox textOrdTotal;
        private System.Windows.Forms.TextBox mnuOrdTotal;
        private System.Windows.Forms.Panel panel5;
        private System.Windows.Forms.Button butOrdSalir;
        private System.Windows.Forms.Button butOrdGuardar;
        private System.Windows.Forms.Button butOrdNuevo;
    }
}