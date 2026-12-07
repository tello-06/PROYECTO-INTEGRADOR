namespace SIGLO360.Presentacion
{
    partial class FrmVentas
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
        // el contenido de este método con el editor de código.
        private void InitializeComponent()
        {
            this.pnlEncabezado = new System.Windows.Forms.Panel();
            this.picIcono = new System.Windows.Forms.PictureBox();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.lblSubtitulo = new System.Windows.Forms.Label();
            this.btnCerrar = new System.Windows.Forms.Button();
            this.toolStrip1 = new System.Windows.Forms.ToolStrip();
            this.btnVerFactura = new System.Windows.Forms.ToolStripButton();
            this.lblBuscar = new System.Windows.Forms.Label();
            this.txtBuscar = new System.Windows.Forms.TextBox();
            this.tlpResumen = new System.Windows.Forms.TableLayoutPanel();
            this.pnlTarjetaFacturas = new System.Windows.Forms.Panel();
            this.pnlColorFacturas = new System.Windows.Forms.Panel();
            this.lblTitFacturas = new System.Windows.Forms.Label();
            this.lblValorFacturas = new System.Windows.Forms.Label();
            this.pnlTarjetaTotal = new System.Windows.Forms.Panel();
            this.pnlColorTotal = new System.Windows.Forms.Panel();
            this.lblTitTotal = new System.Windows.Forms.Label();
            this.lblValorTotal = new System.Windows.Forms.Label();
            this.pnlLista = new System.Windows.Forms.Panel();
            this.lblSeccionLista = new System.Windows.Forms.Label();
            this.lblConteo = new System.Windows.Forms.Label();
            this.dgvVentas = new System.Windows.Forms.DataGridView();
            this.colFactura = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colFecha = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPedido = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCliente = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colEntrega = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colUnidades = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSubtotal = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colEnvio = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTotal = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAtendido = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlEncabezado.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picIcono)).BeginInit();
            this.toolStrip1.SuspendLayout();
            this.tlpResumen.SuspendLayout();
            this.pnlTarjetaFacturas.SuspendLayout();
            this.pnlTarjetaTotal.SuspendLayout();
            this.pnlLista.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvVentas)).BeginInit();
            this.SuspendLayout();
            //
            // pnlEncabezado
            //
            this.pnlEncabezado.Controls.Add(this.picIcono);
            this.pnlEncabezado.Controls.Add(this.lblTitulo);
            this.pnlEncabezado.Controls.Add(this.lblSubtitulo);
            this.pnlEncabezado.Controls.Add(this.btnCerrar);
            this.pnlEncabezado.BackColor = System.Drawing.Color.FromArgb(31, 42, 68);
            this.pnlEncabezado.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlEncabezado.Location = new System.Drawing.Point(0, 0);
            this.pnlEncabezado.Name = "pnlEncabezado";
            this.pnlEncabezado.Size = new System.Drawing.Size(1100, 56);
            this.pnlEncabezado.TabIndex = 0;
            //
            // picIcono
            //
            this.picIcono.Image = global::SIGLO360.Properties.Resources.ventas32;
            this.picIcono.Location = new System.Drawing.Point(18, 12);
            this.picIcono.Name = "picIcono";
            this.picIcono.Size = new System.Drawing.Size(32, 32);
            this.picIcono.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.picIcono.TabStop = false;
            this.picIcono.TabIndex = 0;
            //
            // lblTitulo
            //
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitulo.ForeColor = System.Drawing.Color.White;
            this.lblTitulo.Location = new System.Drawing.Point(58, 4);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Text = "Historial de ventas";
            this.lblTitulo.TabIndex = 1;
            //
            // lblSubtitulo
            //
            this.lblSubtitulo.AutoSize = true;
            this.lblSubtitulo.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSubtitulo.ForeColor = System.Drawing.Color.FromArgb(169, 180, 207);
            this.lblSubtitulo.Location = new System.Drawing.Point(60, 32);
            this.lblSubtitulo.Name = "lblSubtitulo";
            this.lblSubtitulo.Text = "Facturas de venta generadas al despachar los pedidos  ·  la más reciente primero";
            this.lblSubtitulo.TabIndex = 2;
            //
            // btnCerrar
            //
            this.btnCerrar.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right));
            this.btnCerrar.BackColor = System.Drawing.Color.FromArgb(31, 42, 68);
            this.btnCerrar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCerrar.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(90, 104, 130);
            this.btnCerrar.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(185, 28, 28);
            this.btnCerrar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCerrar.ForeColor = System.Drawing.Color.White;
            this.btnCerrar.Image = global::SIGLO360.Properties.Resources.cerrar;
            this.btnCerrar.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnCerrar.Location = new System.Drawing.Point(990, 12);
            this.btnCerrar.Name = "btnCerrar";
            this.btnCerrar.Size = new System.Drawing.Size(96, 32);
            this.btnCerrar.Text = "Cerrar";
            this.btnCerrar.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnCerrar.UseVisualStyleBackColor = false;
            this.btnCerrar.Click += new System.EventHandler(this.btnCerrar_Click);
            this.btnCerrar.TabIndex = 3;
            //
            // toolStrip1
            //
            this.toolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.btnVerFactura});
            this.toolStrip1.BackColor = System.Drawing.Color.White;
            this.toolStrip1.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.toolStrip1.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.toolStrip1.Location = new System.Drawing.Point(0, 56);
            this.toolStrip1.Name = "toolStrip1";
            this.toolStrip1.Padding = new System.Windows.Forms.Padding(8, 2, 8, 2);
            this.toolStrip1.Size = new System.Drawing.Size(1100, 56);
            this.toolStrip1.Text = "toolStrip1";
            this.toolStrip1.TabIndex = 1;
            //
            // btnVerFactura
            //
            this.btnVerFactura.Image = global::SIGLO360.Properties.Resources.ventas;
            this.btnVerFactura.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btnVerFactura.Name = "btnVerFactura";
            this.btnVerFactura.Size = new System.Drawing.Size(72, 49);
            this.btnVerFactura.Text = "Ver factura";
            this.btnVerFactura.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.btnVerFactura.ToolTipText = "Abrir la factura de la venta seleccionada";
            this.btnVerFactura.Click += new System.EventHandler(this.btnVerFactura_Click);
            //
            // tlpResumen
            //
            this.tlpResumen.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right));
            this.tlpResumen.BackColor = System.Drawing.Color.Transparent;
            this.tlpResumen.ColumnCount = 2;
            this.tlpResumen.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpResumen.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpResumen.Controls.Add(this.pnlTarjetaFacturas, 0, 0);
            this.tlpResumen.Controls.Add(this.pnlTarjetaTotal, 1, 0);
            this.tlpResumen.Location = new System.Drawing.Point(14, 124);
            this.tlpResumen.Name = "tlpResumen";
            this.tlpResumen.RowCount = 1;
            this.tlpResumen.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpResumen.Size = new System.Drawing.Size(1072, 76);
            this.tlpResumen.TabIndex = 2;
            //
            // pnlTarjetaFacturas
            //
            this.pnlTarjetaFacturas.BackColor = System.Drawing.Color.White;
            this.pnlTarjetaFacturas.Controls.Add(this.lblTitFacturas);
            this.pnlTarjetaFacturas.Controls.Add(this.lblValorFacturas);
            this.pnlTarjetaFacturas.Controls.Add(this.pnlColorFacturas);
            this.pnlTarjetaFacturas.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlTarjetaFacturas.Margin = new System.Windows.Forms.Padding(0, 0, 6, 0);
            this.pnlTarjetaFacturas.Name = "pnlTarjetaFacturas";
            this.pnlTarjetaFacturas.TabIndex = 0;
            //
            // pnlColorFacturas
            //
            this.pnlColorFacturas.BackColor = System.Drawing.Color.FromArgb(42, 120, 214);
            this.pnlColorFacturas.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlColorFacturas.Name = "pnlColorFacturas";
            this.pnlColorFacturas.Size = new System.Drawing.Size(5, 76);
            this.pnlColorFacturas.TabIndex = 0;
            //
            // lblTitFacturas
            //
            this.lblTitFacturas.AutoSize = true;
            this.lblTitFacturas.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitFacturas.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblTitFacturas.Location = new System.Drawing.Point(18, 12);
            this.lblTitFacturas.Name = "lblTitFacturas";
            this.lblTitFacturas.Text = "Facturas";
            this.lblTitFacturas.TabIndex = 1;
            //
            // lblValorFacturas
            //
            this.lblValorFacturas.AutoSize = true;
            this.lblValorFacturas.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblValorFacturas.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lblValorFacturas.Location = new System.Drawing.Point(16, 30);
            this.lblValorFacturas.Name = "lblValorFacturas";
            this.lblValorFacturas.Text = "0";
            this.lblValorFacturas.TabIndex = 2;
            //
            // pnlTarjetaTotal
            //
            this.pnlTarjetaTotal.BackColor = System.Drawing.Color.White;
            this.pnlTarjetaTotal.Controls.Add(this.lblTitTotal);
            this.pnlTarjetaTotal.Controls.Add(this.lblValorTotal);
            this.pnlTarjetaTotal.Controls.Add(this.pnlColorTotal);
            this.pnlTarjetaTotal.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlTarjetaTotal.Margin = new System.Windows.Forms.Padding(6, 0, 0, 0);
            this.pnlTarjetaTotal.Name = "pnlTarjetaTotal";
            this.pnlTarjetaTotal.TabIndex = 1;
            //
            // pnlColorTotal
            //
            this.pnlColorTotal.BackColor = System.Drawing.Color.FromArgb(21, 128, 61);
            this.pnlColorTotal.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlColorTotal.Name = "pnlColorTotal";
            this.pnlColorTotal.Size = new System.Drawing.Size(5, 76);
            this.pnlColorTotal.TabIndex = 0;
            //
            // lblTitTotal
            //
            this.lblTitTotal.AutoSize = true;
            this.lblTitTotal.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitTotal.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblTitTotal.Location = new System.Drawing.Point(18, 12);
            this.lblTitTotal.Name = "lblTitTotal";
            this.lblTitTotal.Text = "Total vendido";
            this.lblTitTotal.TabIndex = 1;
            //
            // lblValorTotal
            //
            this.lblValorTotal.AutoSize = true;
            this.lblValorTotal.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblValorTotal.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lblValorTotal.Location = new System.Drawing.Point(16, 30);
            this.lblValorTotal.Name = "lblValorTotal";
            this.lblValorTotal.Text = "$ 0";
            this.lblValorTotal.TabIndex = 2;
            //
            // pnlLista
            //
            this.pnlLista.Controls.Add(this.lblSeccionLista);
            this.pnlLista.Controls.Add(this.lblConteo);
            this.pnlLista.Controls.Add(this.lblBuscar);
            this.pnlLista.Controls.Add(this.txtBuscar);
            this.pnlLista.Controls.Add(this.dgvVentas);
            this.pnlLista.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right));
            this.pnlLista.BackColor = System.Drawing.Color.White;
            this.pnlLista.Location = new System.Drawing.Point(14, 212);
            this.pnlLista.Name = "pnlLista";
            this.pnlLista.Size = new System.Drawing.Size(1072, 376);
            this.pnlLista.TabIndex = 3;
            //
            // lblSeccionLista
            //
            this.lblSeccionLista.AutoSize = true;
            this.lblSeccionLista.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSeccionLista.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lblSeccionLista.Location = new System.Drawing.Point(16, 12);
            this.lblSeccionLista.Name = "lblSeccionLista";
            this.lblSeccionLista.Text = "Facturas de venta";
            this.lblSeccionLista.TabIndex = 0;
            //
            // lblConteo
            //
            this.lblConteo.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right));
            this.lblConteo.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblConteo.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblConteo.Location = new System.Drawing.Point(160, 15);
            this.lblConteo.Name = "lblConteo";
            this.lblConteo.Size = new System.Drawing.Size(560, 20);
            this.lblConteo.Text = "";
            this.lblConteo.TabIndex = 1;
            //
            // lblBuscar
            //
            this.lblBuscar.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right));
            this.lblBuscar.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBuscar.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblBuscar.Location = new System.Drawing.Point(726, 15);
            this.lblBuscar.Name = "lblBuscar";
            this.lblBuscar.Size = new System.Drawing.Size(84, 20);
            this.lblBuscar.Text = "Buscar:";
            this.lblBuscar.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblBuscar.TabIndex = 3;
            //
            // txtBuscar
            //
            this.txtBuscar.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right));
            this.txtBuscar.Location = new System.Drawing.Point(816, 12);
            this.txtBuscar.Name = "txtBuscar";
            this.txtBuscar.Size = new System.Drawing.Size(240, 25);
            this.txtBuscar.TabIndex = 4;
            this.txtBuscar.TextChanged += new System.EventHandler(this.txtBuscar_TextChanged);
            //
            // dgvVentas
            //
            this.dgvVentas.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colFactura,
            this.colFecha,
            this.colPedido,
            this.colCliente,
            this.colEntrega,
            this.colUnidades,
            this.colSubtotal,
            this.colEnvio,
            this.colTotal,
            this.colAtendido});
            this.dgvVentas.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right));
            this.dgvVentas.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvVentas.Location = new System.Drawing.Point(16, 44);
            this.dgvVentas.Name = "dgvVentas";
            this.dgvVentas.Size = new System.Drawing.Size(1040, 316);
            this.dgvVentas.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvVentas_CellDoubleClick);
            this.dgvVentas.TabIndex = 2;
            //
            // colFactura
            //
            this.colFactura.FillWeight = 85F;
            this.colFactura.HeaderText = "Factura N.º";
            this.colFactura.Name = "colFactura";
            this.colFactura.ReadOnly = true;
            //
            // colFecha
            //
            this.colFecha.FillWeight = 115F;
            this.colFecha.HeaderText = "Fecha de venta";
            this.colFecha.Name = "colFecha";
            this.colFecha.ReadOnly = true;
            //
            // colPedido
            //
            this.colPedido.FillWeight = 62F;
            this.colPedido.HeaderText = "Pedido";
            this.colPedido.Name = "colPedido";
            this.colPedido.ReadOnly = true;
            //
            // colCliente
            //
            this.colCliente.FillWeight = 150F;
            this.colCliente.HeaderText = "Cliente";
            this.colCliente.Name = "colCliente";
            this.colCliente.ReadOnly = true;
            //
            // colEntrega
            //
            this.colEntrega.FillWeight = 68F;
            this.colEntrega.HeaderText = "Entrega";
            this.colEntrega.Name = "colEntrega";
            this.colEntrega.ReadOnly = true;
            //
            // colUnidades
            //
            this.colUnidades.FillWeight = 42F;
            this.colUnidades.HeaderText = "Und.";
            this.colUnidades.Name = "colUnidades";
            this.colUnidades.ReadOnly = true;
            //
            // colSubtotal
            //
            this.colSubtotal.FillWeight = 78F;
            this.colSubtotal.HeaderText = "Productos";
            this.colSubtotal.Name = "colSubtotal";
            this.colSubtotal.ReadOnly = true;
            //
            // colEnvio
            //
            this.colEnvio.FillWeight = 72F;
            this.colEnvio.HeaderText = "Domicilio";
            this.colEnvio.Name = "colEnvio";
            this.colEnvio.ReadOnly = true;
            //
            // colTotal
            //
            this.colTotal.FillWeight = 82F;
            this.colTotal.HeaderText = "Total";
            this.colTotal.Name = "colTotal";
            this.colTotal.ReadOnly = true;
            //
            // colAtendido
            //
            this.colAtendido.FillWeight = 60F;
            this.colAtendido.HeaderText = "Atendió";
            this.colAtendido.Name = "colAtendido";
            this.colAtendido.ReadOnly = true;
            //
            // FrmVentas
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(243, 245, 249);
            this.ClientSize = new System.Drawing.Size(1100, 600);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Name = "FrmVentas";
            this.Text = "Historial de ventas";
            this.Load += new System.EventHandler(this.FrmVentas_Load);
            this.Activated += new System.EventHandler(this.FrmVentas_Activated);
            this.Controls.Add(this.pnlLista);
            this.Controls.Add(this.tlpResumen);
            this.Controls.Add(this.pnlEncabezado);
            this.Controls.Add(this.toolStrip1);
            ((System.ComponentModel.ISupportInitialize)(this.dgvVentas)).EndInit();
            this.pnlLista.ResumeLayout(false);
            this.pnlLista.PerformLayout();
            this.pnlTarjetaTotal.ResumeLayout(false);
            this.pnlTarjetaTotal.PerformLayout();
            this.pnlTarjetaFacturas.ResumeLayout(false);
            this.pnlTarjetaFacturas.PerformLayout();
            this.tlpResumen.ResumeLayout(false);
            this.toolStrip1.ResumeLayout(false);
            this.toolStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picIcono)).EndInit();
            this.pnlEncabezado.ResumeLayout(false);
            this.pnlEncabezado.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Panel pnlEncabezado;
        private System.Windows.Forms.PictureBox picIcono;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblSubtitulo;
        private System.Windows.Forms.Button btnCerrar;
        private System.Windows.Forms.ToolStrip toolStrip1;
        private System.Windows.Forms.ToolStripButton btnVerFactura;
        private System.Windows.Forms.Label lblBuscar;
        private System.Windows.Forms.TextBox txtBuscar;
        private System.Windows.Forms.TableLayoutPanel tlpResumen;
        private System.Windows.Forms.Panel pnlTarjetaFacturas;
        private System.Windows.Forms.Panel pnlColorFacturas;
        private System.Windows.Forms.Label lblTitFacturas;
        private System.Windows.Forms.Label lblValorFacturas;
        private System.Windows.Forms.Panel pnlTarjetaTotal;
        private System.Windows.Forms.Panel pnlColorTotal;
        private System.Windows.Forms.Label lblTitTotal;
        private System.Windows.Forms.Label lblValorTotal;
        private System.Windows.Forms.Panel pnlLista;
        private System.Windows.Forms.Label lblSeccionLista;
        private System.Windows.Forms.Label lblConteo;
        private System.Windows.Forms.DataGridView dgvVentas;
        private System.Windows.Forms.DataGridViewTextBoxColumn colFactura;
        private System.Windows.Forms.DataGridViewTextBoxColumn colFecha;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPedido;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCliente;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEntrega;
        private System.Windows.Forms.DataGridViewTextBoxColumn colUnidades;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSubtotal;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEnvio;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTotal;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAtendido;
    }
}
