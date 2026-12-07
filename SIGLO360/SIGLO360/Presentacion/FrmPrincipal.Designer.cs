namespace SIGLO360.Presentacion
{
    partial class FrmPrincipal
    {
        // Variable del diseñador necesaria
        private System.ComponentModel.IContainer components = null;

        // Limpiar los recursos que se estén usando.
        // <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms
        // Método necesario para admitir el Diseñador. No se puede modificar
        // el contenido de este método con el editor de código
        private void InitializeComponent()
        {
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.lblEstado = new System.Windows.Forms.ToolStripStatusLabel();
            this.progresoEstado = new System.Windows.Forms.ToolStripProgressBar();
            this.lblResumen = new System.Windows.Forms.ToolStripStatusLabel();
            this.lblFecha = new System.Windows.Forms.ToolStripStatusLabel();
            this.toolStrip1 = new System.Windows.Forms.ToolStrip();
            this.tsbProductos = new System.Windows.Forms.ToolStripButton();
            this.tsbInventario = new System.Windows.Forms.ToolStripButton();
            this.tsbEstanterias = new System.Windows.Forms.ToolStripButton();
            this.tsbPedidos = new System.Windows.Forms.ToolStripButton();
            this.tsbVentas = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.tsbSalir = new System.Windows.Forms.ToolStripButton();
            this.statusStrip1.SuspendLayout();
            this.toolStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // statusStrip1
            // 
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.lblEstado,
            this.progresoEstado,
            this.lblResumen,
            this.lblFecha});
            this.statusStrip1.BackColor = System.Drawing.Color.White;
            this.statusStrip1.Location = new System.Drawing.Point(0, 678);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Size = new System.Drawing.Size(1184, 22);
            this.statusStrip1.Text = "statusStrip1";
            this.statusStrip1.TabIndex = 0;
            // 
            // lblEstado
            // 
            this.lblEstado.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblEstado.Name = "lblEstado";
            this.lblEstado.Size = new System.Drawing.Size(700, 17);
            this.lblEstado.Spring = true;
            this.lblEstado.Text = "Listo";
            this.lblEstado.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // progresoEstado
            // 
            this.progresoEstado.Name = "progresoEstado";
            this.progresoEstado.Size = new System.Drawing.Size(100, 16);
            this.progresoEstado.Visible = false;
            // 
            // lblResumen
            // 
            this.lblResumen.BorderSides = System.Windows.Forms.ToolStripStatusLabelBorderSides.Left;
            this.lblResumen.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lblResumen.Name = "lblResumen";
            this.lblResumen.Padding = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.lblResumen.Size = new System.Drawing.Size(300, 17);
            this.lblResumen.Text = "Productos: 0";
            // 
            // lblFecha
            // 
            this.lblFecha.BorderSides = System.Windows.Forms.ToolStripStatusLabelBorderSides.Left;
            this.lblFecha.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblFecha.Name = "lblFecha";
            this.lblFecha.Padding = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.lblFecha.Size = new System.Drawing.Size(150, 17);
            this.lblFecha.Text = "fecha";
            // 
            // toolStrip1
            // 
            this.toolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsbProductos,
            this.tsbInventario,
            this.tsbEstanterias,
            this.tsbPedidos,
            this.tsbVentas,
            this.toolStripSeparator1,
            this.tsbSalir});
            this.toolStrip1.BackColor = System.Drawing.Color.White;
            this.toolStrip1.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.toolStrip1.ImageScalingSize = new System.Drawing.Size(32, 32);
            this.toolStrip1.Location = new System.Drawing.Point(0, 0);
            this.toolStrip1.Name = "toolStrip1";
            this.toolStrip1.Padding = new System.Windows.Forms.Padding(8, 2, 8, 2);
            this.toolStrip1.Size = new System.Drawing.Size(1184, 61);
            this.toolStrip1.Text = "toolStrip1";
            this.toolStrip1.TabIndex = 1;
            // 
            // tsbProductos
            // 
            this.tsbProductos.Image = global::SIGLO360.Properties.Resources.productos32;
            this.tsbProductos.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbProductos.Name = "tsbProductos";
            this.tsbProductos.Padding = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.tsbProductos.Size = new System.Drawing.Size(86, 54);
            this.tsbProductos.Text = "Productos";
            this.tsbProductos.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.tsbProductos.ToolTipText = "Catálogo de productos (qué se vende)";
            this.tsbProductos.Click += new System.EventHandler(this.tsbProductos_Click);
            //
            // tsbInventario
            //
            this.tsbInventario.Image = global::SIGLO360.Properties.Resources.inventario32;
            this.tsbInventario.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbInventario.Name = "tsbInventario";
            this.tsbInventario.Padding = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.tsbInventario.Size = new System.Drawing.Size(86, 54);
            this.tsbInventario.Text = "Inventario";
            this.tsbInventario.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.tsbInventario.ToolTipText = "Existencias, lotes y entradas de mercancía (cuánto hay)";
            this.tsbInventario.Click += new System.EventHandler(this.tsbInventario_Click);
            // 
            // tsbEstanterias
            // 
            this.tsbEstanterias.Image = global::SIGLO360.Properties.Resources.estanterias32;
            this.tsbEstanterias.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbEstanterias.Name = "tsbEstanterias";
            this.tsbEstanterias.Padding = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.tsbEstanterias.Size = new System.Drawing.Size(86, 54);
            this.tsbEstanterias.Text = "Estanterías";
            this.tsbEstanterias.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.tsbEstanterias.ToolTipText = "Gestión de estanterías";
            this.tsbEstanterias.Click += new System.EventHandler(this.tsbEstanterias_Click);
            // 
            // tsbPedidos
            // 
            this.tsbPedidos.Image = global::SIGLO360.Properties.Resources.pedidos32;
            this.tsbPedidos.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbPedidos.Name = "tsbPedidos";
            this.tsbPedidos.Padding = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.tsbPedidos.Size = new System.Drawing.Size(86, 54);
            this.tsbPedidos.Text = "Pedidos";
            this.tsbPedidos.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.tsbPedidos.ToolTipText = "Pedidos y cola de despacho";
            this.tsbPedidos.Click += new System.EventHandler(this.tsbPedidos_Click);
            // 
            // tsbVentas
            // 
            this.tsbVentas.Image = global::SIGLO360.Properties.Resources.ventas32;
            this.tsbVentas.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbVentas.Name = "tsbVentas";
            this.tsbVentas.Padding = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.tsbVentas.Size = new System.Drawing.Size(86, 54);
            this.tsbVentas.Text = "Ventas";
            this.tsbVentas.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.tsbVentas.ToolTipText = "Historial de ventas (facturas)";
            this.tsbVentas.Click += new System.EventHandler(this.tsbVentas_Click);
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(6, 52);
            // 
            // tsbSalir
            // 
            this.tsbSalir.Image = global::SIGLO360.Properties.Resources.salir32;
            this.tsbSalir.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbSalir.Name = "tsbSalir";
            this.tsbSalir.Padding = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.tsbSalir.Size = new System.Drawing.Size(86, 54);
            this.tsbSalir.Text = "Salir";
            this.tsbSalir.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.tsbSalir.ToolTipText = "Cerrar el programa";
            this.tsbSalir.Click += new System.EventHandler(this.tsbSalir_Click);
            // 
            // FrmPrincipal
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1184, 700);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.IsMdiContainer = true;
            this.MinimumSize = new System.Drawing.Size(1000, 640);
            this.Name = "FrmPrincipal";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "SIGLO 360 - Minimercado";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.FrmPrincipal_Load);
            this.MdiChildActivate += new System.EventHandler(this.FrmPrincipal_MdiChildActivate);
            this.Controls.Add(this.statusStrip1);
            this.Controls.Add(this.toolStrip1);
            this.toolStrip1.ResumeLayout(false);
            this.toolStrip1.PerformLayout();
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripStatusLabel lblEstado;
        private System.Windows.Forms.ToolStripProgressBar progresoEstado;
        private System.Windows.Forms.ToolStripStatusLabel lblResumen;
        private System.Windows.Forms.ToolStripStatusLabel lblFecha;
        private System.Windows.Forms.ToolStrip toolStrip1;
        private System.Windows.Forms.ToolStripButton tsbProductos;
        private System.Windows.Forms.ToolStripButton tsbInventario;
        private System.Windows.Forms.ToolStripButton tsbEstanterias;
        private System.Windows.Forms.ToolStripButton tsbPedidos;
        private System.Windows.Forms.ToolStripButton tsbVentas;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripButton tsbSalir;
    }
}
