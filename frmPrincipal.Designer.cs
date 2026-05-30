namespace YRH___PII__Restaurante
{
    partial class frmPrincipal
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmPrincipal));
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.mnuCatalogo = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuCatProductos = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuCatPacientes = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuCatSalir = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuProcesos = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuProOrdendePedido = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuAyuda = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuAyuAcercaDe = new System.Windows.Forms.ToolStripMenuItem();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuCatalogo,
            this.mnuProcesos,
            this.mnuAyuda});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(800, 28);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // mnuCatalogo
            // 
            this.mnuCatalogo.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuCatProductos,
            this.mnuCatPacientes,
            this.mnuCatSalir});
            this.mnuCatalogo.Name = "mnuCatalogo";
            this.mnuCatalogo.Size = new System.Drawing.Size(84, 24);
            this.mnuCatalogo.Text = "&Catalogo";
            // 
            // mnuCatProductos
            // 
            this.mnuCatProductos.Name = "mnuCatProductos";
            this.mnuCatProductos.Size = new System.Drawing.Size(224, 26);
            this.mnuCatProductos.Text = "&Productos";
            this.mnuCatProductos.Click += new System.EventHandler(this.mnuCatProductos_Click);
            // 
            // mnuCatPacientes
            // 
            this.mnuCatPacientes.Name = "mnuCatPacientes";
            this.mnuCatPacientes.Size = new System.Drawing.Size(224, 26);
            this.mnuCatPacientes.Text = "P&acientes";
            this.mnuCatPacientes.Click += new System.EventHandler(this.mnuCatPacientes_Click);
            // 
            // mnuCatSalir
            // 
            this.mnuCatSalir.Name = "mnuCatSalir";
            this.mnuCatSalir.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Alt | System.Windows.Forms.Keys.F4)));
            this.mnuCatSalir.Size = new System.Drawing.Size(224, 26);
            this.mnuCatSalir.Text = "&Salir";
            this.mnuCatSalir.Click += new System.EventHandler(this.mnuCatSalir_Click);
            // 
            // mnuProcesos
            // 
            this.mnuProcesos.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuProOrdendePedido});
            this.mnuProcesos.Name = "mnuProcesos";
            this.mnuProcesos.Size = new System.Drawing.Size(81, 24);
            this.mnuProcesos.Text = "&Procesos";
            // 
            // mnuProOrdendePedido
            // 
            this.mnuProOrdendePedido.Name = "mnuProOrdendePedido";
            this.mnuProOrdendePedido.Size = new System.Drawing.Size(224, 26);
            this.mnuProOrdendePedido.Text = "&Orden de pedido";
            this.mnuProOrdendePedido.Click += new System.EventHandler(this.mnuProOrdendePedido_Click);
            // 
            // mnuAyuda
            // 
            this.mnuAyuda.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuAyuAcercaDe});
            this.mnuAyuda.Name = "mnuAyuda";
            this.mnuAyuda.Size = new System.Drawing.Size(65, 24);
            this.mnuAyuda.Text = "&Ayuda";
            // 
            // mnuAyuAcercaDe
            // 
            this.mnuAyuAcercaDe.Name = "mnuAyuAcercaDe";
            this.mnuAyuAcercaDe.Size = new System.Drawing.Size(224, 26);
            this.mnuAyuAcercaDe.Text = "A&cerca de...";
            this.mnuAyuAcercaDe.Click += new System.EventHandler(this.mnuAyuAcercaDe_Click);
            // 
            // frmPrincipal
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.menuStrip1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "frmPrincipal";
            this.Text = "Restaurante \"Comida Feliz\"";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frmPrincipal_FormClosing);
            this.Load += new System.EventHandler(this.Form1_Load);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem mnuCatalogo;
        private System.Windows.Forms.ToolStripMenuItem mnuCatProductos;
        private System.Windows.Forms.ToolStripMenuItem mnuCatPacientes;
        private System.Windows.Forms.ToolStripMenuItem mnuCatSalir;
        private System.Windows.Forms.ToolStripMenuItem mnuProcesos;
        private System.Windows.Forms.ToolStripMenuItem mnuProOrdendePedido;
        private System.Windows.Forms.ToolStripMenuItem mnuAyuda;
        private System.Windows.Forms.ToolStripMenuItem mnuAyuAcercaDe;
    }
}

