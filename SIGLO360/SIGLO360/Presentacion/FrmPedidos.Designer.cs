namespace SIGLO360.Presentacion
{
    partial class FrmPedidos
    {
        // Variable del diseñador necesaria.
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
            this.pnlLista = new System.Windows.Forms.Panel();
            this.lblSeccionLista = new System.Windows.Forms.Label();
            this.lblSiguiente = new System.Windows.Forms.Label();
            this.dgvPedidos = new System.Windows.Forms.DataGridView();
            this.colTurno = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPedido = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPrioridad = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colFecha = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCliente = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colBarrio = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colEntrega = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colUnidades = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTotal = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colEstado = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlDetalle = new System.Windows.Forms.Panel();
            this.lblSeccionDetalle = new System.Windows.Forms.Label();
            this.lblPedido = new System.Windows.Forms.Label();
            this.lblCliente = new System.Windows.Forms.Label();
            this.lblTelefono = new System.Windows.Forms.Label();
            this.lblDireccion = new System.Windows.Forms.Label();
            this.lblFecha = new System.Windows.Forms.Label();
            this.lblEstado = new System.Windows.Forms.Label();
            this.dgvItems = new System.Windows.Forms.DataGridView();
            this.colProducto = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCantidad = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPesoItem = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPrecioItem = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSubtotal = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblTotal = new System.Windows.Forms.Label();
            this.lnEntrega = new System.Windows.Forms.Panel();
            this.lblSeccionEntrega = new System.Windows.Forms.Label();
            this.lblModalidad = new System.Windows.Forms.Label();
            this.lblTitDistancia = new System.Windows.Forms.Label();
            this.lblDistancia = new System.Windows.Forms.Label();
            this.lblTitPeso = new System.Windows.Forms.Label();
            this.lblPeso = new System.Windows.Forms.Label();
            this.lblTitCosto = new System.Windows.Forms.Label();
            this.lblCostoDomicilio = new System.Windows.Forms.Label();
            this.lblTitPorKm = new System.Windows.Forms.Label();
            this.lblPorKm = new System.Windows.Forms.Label();
            this.lblTitPorKg = new System.Windows.Forms.Label();
            this.lblPorKg = new System.Windows.Forms.Label();
            this.lblNotaEntrega = new System.Windows.Forms.Label();
            this.pnlEncabezado = new System.Windows.Forms.Panel();
            this.picIcono = new System.Windows.Forms.PictureBox();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.lblSubtitulo = new System.Windows.Forms.Label();
            this.btnCerrar = new System.Windows.Forms.Button();
            this.toolStrip1 = new System.Windows.Forms.ToolStrip();
            this.btnNuevoPedido = new System.Windows.Forms.ToolStripButton();
            this.btnDespachar = new System.Windows.Forms.ToolStripButton();
            this.btnEntregado = new System.Windows.Forms.ToolStripButton();
            this.btnCancelar = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.lblFiltro = new System.Windows.Forms.ToolStripLabel();
            this.cboFiltro = new System.Windows.Forms.ToolStripComboBox();
            this.pnlLista.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPedidos)).BeginInit();
            this.pnlDetalle.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvItems)).BeginInit();
            this.lnEntrega.SuspendLayout();
            this.pnlEncabezado.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picIcono)).BeginInit();
            this.toolStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlLista
            // 
            this.pnlLista.Controls.Add(this.lblSeccionLista);
            this.pnlLista.Controls.Add(this.lblSiguiente);
            this.pnlLista.Controls.Add(this.dgvPedidos);
            this.pnlLista.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right));
            this.pnlLista.BackColor = System.Drawing.Color.White;
            this.pnlLista.Location = new System.Drawing.Point(14, 124);
            this.pnlLista.Name = "pnlLista";
            this.pnlLista.Size = new System.Drawing.Size(620, 464);
            this.pnlLista.TabIndex = 0;
            // 
            // lblSeccionLista
            // 
            this.lblSeccionLista.AutoSize = true;
            this.lblSeccionLista.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSeccionLista.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lblSeccionLista.Location = new System.Drawing.Point(16, 12);
            this.lblSeccionLista.Name = "lblSeccionLista";
            this.lblSeccionLista.Text = "Pedidos";
            this.lblSeccionLista.TabIndex = 1;
            // 
            // lblSiguiente
            // 
            this.lblSiguiente.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSiguiente.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblSiguiente.Location = new System.Drawing.Point(90, 15);
            this.lblSiguiente.Name = "lblSiguiente";
            this.lblSiguiente.Size = new System.Drawing.Size(514, 20);
            this.lblSiguiente.Text = "";
            this.lblSiguiente.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right));
            this.lblSiguiente.TabIndex = 2;
            // 
            // dgvPedidos
            // 
            this.dgvPedidos.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colTurno,
            this.colPedido,
            this.colPrioridad,
            this.colFecha,
            this.colCliente,
            this.colBarrio,
            this.colEntrega,
            this.colUnidades,
            this.colTotal,
            this.colEstado});
            this.dgvPedidos.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right));
            this.dgvPedidos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPedidos.Location = new System.Drawing.Point(16, 44);
            this.dgvPedidos.Name = "dgvPedidos";
            this.dgvPedidos.Size = new System.Drawing.Size(588, 404);
            this.dgvPedidos.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvPedidos_CellClick);
            this.dgvPedidos.TabIndex = 3;
            // 
            // colTurno
            // 
            this.colTurno.FillWeight = 45F;
            this.colTurno.HeaderText = "Turno";
            this.colTurno.Name = "colTurno";
            this.colTurno.ReadOnly = true;
            // 
            // colPedido
            // 
            this.colPedido.FillWeight = 60F;
            this.colPedido.HeaderText = "Pedido";
            this.colPedido.Name = "colPedido";
            this.colPedido.ReadOnly = true;
            // 
            // colPrioridad
            // 
            this.colPrioridad.FillWeight = 65F;
            this.colPrioridad.HeaderText = "Prioridad";
            this.colPrioridad.Name = "colPrioridad";
            this.colPrioridad.ReadOnly = true;
            // 
            // colFecha
            // 
            this.colFecha.FillWeight = 75F;
            this.colFecha.HeaderText = "Fecha";
            this.colFecha.Name = "colFecha";
            this.colFecha.ReadOnly = true;
            // 
            // colCliente
            // 
            this.colCliente.FillWeight = 140F;
            this.colCliente.HeaderText = "Cliente";
            this.colCliente.Name = "colCliente";
            this.colCliente.ReadOnly = true;
            // 
            // colBarrio
            // 
            this.colBarrio.FillWeight = 80F;
            this.colBarrio.HeaderText = "Barrio";
            this.colBarrio.Name = "colBarrio";
            this.colBarrio.ReadOnly = true;
            // 
            // colEntrega
            // 
            this.colEntrega.FillWeight = 70F;
            this.colEntrega.HeaderText = "Entrega";
            this.colEntrega.Name = "colEntrega";
            this.colEntrega.ReadOnly = true;
            // 
            // colUnidades
            // 
            this.colUnidades.FillWeight = 40F;
            this.colUnidades.HeaderText = "Und.";
            this.colUnidades.Name = "colUnidades";
            this.colUnidades.ReadOnly = true;
            // 
            // colTotal
            // 
            this.colTotal.FillWeight = 70F;
            this.colTotal.HeaderText = "Total";
            this.colTotal.Name = "colTotal";
            this.colTotal.ReadOnly = true;
            // 
            // colEstado
            // 
            this.colEstado.FillWeight = 75F;
            this.colEstado.HeaderText = "Estado";
            this.colEstado.Name = "colEstado";
            this.colEstado.ReadOnly = true;
            // 
            // pnlDetalle
            // 
            this.pnlDetalle.Controls.Add(this.lblSeccionDetalle);
            this.pnlDetalle.Controls.Add(this.lblPedido);
            this.pnlDetalle.Controls.Add(this.lblCliente);
            this.pnlDetalle.Controls.Add(this.lblTelefono);
            this.pnlDetalle.Controls.Add(this.lblDireccion);
            this.pnlDetalle.Controls.Add(this.lblFecha);
            this.pnlDetalle.Controls.Add(this.lblEstado);
            this.pnlDetalle.Controls.Add(this.dgvItems);
            this.pnlDetalle.Controls.Add(this.lblTotal);
            this.pnlDetalle.Controls.Add(this.lnEntrega);
            this.pnlDetalle.Controls.Add(this.lblSeccionEntrega);
            this.pnlDetalle.Controls.Add(this.lblModalidad);
            this.pnlDetalle.Controls.Add(this.lblTitDistancia);
            this.pnlDetalle.Controls.Add(this.lblDistancia);
            this.pnlDetalle.Controls.Add(this.lblTitPeso);
            this.pnlDetalle.Controls.Add(this.lblPeso);
            this.pnlDetalle.Controls.Add(this.lblTitCosto);
            this.pnlDetalle.Controls.Add(this.lblCostoDomicilio);
            this.pnlDetalle.Controls.Add(this.lblTitPorKm);
            this.pnlDetalle.Controls.Add(this.lblPorKm);
            this.pnlDetalle.Controls.Add(this.lblTitPorKg);
            this.pnlDetalle.Controls.Add(this.lblPorKg);
            this.pnlDetalle.Controls.Add(this.lblNotaEntrega);
            this.pnlDetalle.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right));
            this.pnlDetalle.BackColor = System.Drawing.Color.White;
            this.pnlDetalle.Location = new System.Drawing.Point(646, 124);
            this.pnlDetalle.Name = "pnlDetalle";
            this.pnlDetalle.Size = new System.Drawing.Size(440, 464);
            this.pnlDetalle.TabIndex = 4;
            // 
            // lblSeccionDetalle
            // 
            this.lblSeccionDetalle.AutoSize = true;
            this.lblSeccionDetalle.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSeccionDetalle.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lblSeccionDetalle.Location = new System.Drawing.Point(16, 12);
            this.lblSeccionDetalle.Name = "lblSeccionDetalle";
            this.lblSeccionDetalle.Text = "Detalle del pedido";
            this.lblSeccionDetalle.TabIndex = 5;
            // 
            // lblPedido
            // 
            this.lblPedido.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPedido.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lblPedido.Location = new System.Drawing.Point(16, 38);
            this.lblPedido.Name = "lblPedido";
            this.lblPedido.Size = new System.Drawing.Size(408, 22);
            this.lblPedido.Text = "";
            this.lblPedido.TabIndex = 6;
            // 
            // lblCliente
            // 
            this.lblCliente.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCliente.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblCliente.Location = new System.Drawing.Point(16, 64);
            this.lblCliente.Name = "lblCliente";
            this.lblCliente.Size = new System.Drawing.Size(408, 20);
            this.lblCliente.Text = "";
            this.lblCliente.TabIndex = 7;
            // 
            // lblTelefono
            // 
            this.lblTelefono.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTelefono.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblTelefono.Location = new System.Drawing.Point(16, 84);
            this.lblTelefono.Name = "lblTelefono";
            this.lblTelefono.Size = new System.Drawing.Size(408, 20);
            this.lblTelefono.Text = "";
            this.lblTelefono.TabIndex = 8;
            // 
            // lblDireccion
            // 
            this.lblDireccion.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDireccion.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblDireccion.Location = new System.Drawing.Point(16, 104);
            this.lblDireccion.Name = "lblDireccion";
            this.lblDireccion.Size = new System.Drawing.Size(408, 20);
            this.lblDireccion.Text = "";
            this.lblDireccion.TabIndex = 9;
            // 
            // lblFecha
            // 
            this.lblFecha.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFecha.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblFecha.Location = new System.Drawing.Point(16, 124);
            this.lblFecha.Name = "lblFecha";
            this.lblFecha.Size = new System.Drawing.Size(408, 20);
            this.lblFecha.Text = "";
            this.lblFecha.TabIndex = 10;
            // 
            // lblEstado
            // 
            this.lblEstado.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEstado.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblEstado.Location = new System.Drawing.Point(16, 144);
            this.lblEstado.Name = "lblEstado";
            this.lblEstado.Size = new System.Drawing.Size(408, 20);
            this.lblEstado.Text = "";
            this.lblEstado.TabIndex = 11;
            // 
            // dgvItems
            // 
            this.dgvItems.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colProducto,
            this.colCantidad,
            this.colPesoItem,
            this.colPrecioItem,
            this.colSubtotal});
            this.dgvItems.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right));
            this.dgvItems.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvItems.Location = new System.Drawing.Point(16, 168);
            this.dgvItems.Name = "dgvItems";
            this.dgvItems.Size = new System.Drawing.Size(408, 116);
            this.dgvItems.TabIndex = 12;
            // 
            // colProducto
            // 
            this.colProducto.FillWeight = 150F;
            this.colProducto.HeaderText = "Producto";
            this.colProducto.Name = "colProducto";
            this.colProducto.ReadOnly = true;
            // 
            // colCantidad
            // 
            this.colCantidad.FillWeight = 45F;
            this.colCantidad.HeaderText = "Cant.";
            this.colCantidad.Name = "colCantidad";
            this.colCantidad.ReadOnly = true;
            // 
            // colPesoItem
            // 
            this.colPesoItem.FillWeight = 55F;
            this.colPesoItem.HeaderText = "Peso";
            this.colPesoItem.Name = "colPesoItem";
            this.colPesoItem.ReadOnly = true;
            // 
            // colPrecioItem
            // 
            this.colPrecioItem.FillWeight = 65F;
            this.colPrecioItem.HeaderText = "Precio";
            this.colPrecioItem.Name = "colPrecioItem";
            this.colPrecioItem.ReadOnly = true;
            // 
            // colSubtotal
            // 
            this.colSubtotal.FillWeight = 75F;
            this.colSubtotal.HeaderText = "Subtotal";
            this.colSubtotal.Name = "colSubtotal";
            this.colSubtotal.ReadOnly = true;
            // 
            // lblTotal
            // 
            this.lblTotal.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotal.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lblTotal.Location = new System.Drawing.Point(16, 288);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Size = new System.Drawing.Size(408, 24);
            this.lblTotal.Text = "";
            this.lblTotal.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right));
            this.lblTotal.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblTotal.TabIndex = 13;
            // 
            // lnEntrega
            // 
            this.lnEntrega.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right));
            this.lnEntrega.BackColor = System.Drawing.Color.FromArgb(225, 230, 238);
            this.lnEntrega.Location = new System.Drawing.Point(16, 318);
            this.lnEntrega.Name = "lnEntrega";
            this.lnEntrega.Size = new System.Drawing.Size(408, 1);
            this.lnEntrega.TabIndex = 14;
            // 
            // lblSeccionEntrega
            // 
            this.lblSeccionEntrega.AutoSize = true;
            this.lblSeccionEntrega.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSeccionEntrega.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lblSeccionEntrega.Location = new System.Drawing.Point(16, 326);
            this.lblSeccionEntrega.Name = "lblSeccionEntrega";
            this.lblSeccionEntrega.Text = "Entrega";
            this.lblSeccionEntrega.TabIndex = 15;
            this.lblSeccionEntrega.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left));
            // 
            // lblModalidad
            // 
            this.lblModalidad.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblModalidad.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lblModalidad.Location = new System.Drawing.Point(90, 328);
            this.lblModalidad.Name = "lblModalidad";
            this.lblModalidad.Size = new System.Drawing.Size(334, 20);
            this.lblModalidad.Text = "";
            this.lblModalidad.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left));
            this.lblModalidad.TabIndex = 16;
            // 
            // lblTitDistancia
            // 
            this.lblTitDistancia.AutoSize = true;
            this.lblTitDistancia.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitDistancia.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblTitDistancia.Location = new System.Drawing.Point(16, 356);
            this.lblTitDistancia.Name = "lblTitDistancia";
            this.lblTitDistancia.Text = "Distancia (d)";
            this.lblTitDistancia.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left));
            this.lblTitDistancia.TabIndex = 17;
            // 
            // lblDistancia
            // 
            this.lblDistancia.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDistancia.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lblDistancia.Location = new System.Drawing.Point(16, 370);
            this.lblDistancia.Name = "lblDistancia";
            this.lblDistancia.Size = new System.Drawing.Size(120, 20);
            this.lblDistancia.Text = "-";
            this.lblDistancia.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left));
            this.lblDistancia.TabIndex = 18;
            // 
            // lblTitPeso
            // 
            this.lblTitPeso.AutoSize = true;
            this.lblTitPeso.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitPeso.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblTitPeso.Location = new System.Drawing.Point(146, 356);
            this.lblTitPeso.Name = "lblTitPeso";
            this.lblTitPeso.Text = "Peso del pedido (w)";
            this.lblTitPeso.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left));
            this.lblTitPeso.TabIndex = 19;
            // 
            // lblPeso
            // 
            this.lblPeso.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPeso.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lblPeso.Location = new System.Drawing.Point(146, 370);
            this.lblPeso.Name = "lblPeso";
            this.lblPeso.Size = new System.Drawing.Size(120, 20);
            this.lblPeso.Text = "-";
            this.lblPeso.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left));
            this.lblPeso.TabIndex = 20;
            // 
            // lblTitCosto
            // 
            this.lblTitCosto.AutoSize = true;
            this.lblTitCosto.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitCosto.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblTitCosto.Location = new System.Drawing.Point(276, 356);
            this.lblTitCosto.Name = "lblTitCosto";
            this.lblTitCosto.Text = "Costo del domicilio C(d,w)";
            this.lblTitCosto.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left));
            this.lblTitCosto.TabIndex = 21;
            // 
            // lblCostoDomicilio
            // 
            this.lblCostoDomicilio.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCostoDomicilio.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lblCostoDomicilio.Location = new System.Drawing.Point(276, 370);
            this.lblCostoDomicilio.Name = "lblCostoDomicilio";
            this.lblCostoDomicilio.Size = new System.Drawing.Size(148, 20);
            this.lblCostoDomicilio.Text = "-";
            this.lblCostoDomicilio.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left));
            this.lblCostoDomicilio.TabIndex = 22;
            // 
            // lblTitPorKm
            // 
            this.lblTitPorKm.AutoSize = true;
            this.lblTitPorKm.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitPorKm.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblTitPorKm.Location = new System.Drawing.Point(16, 396);
            this.lblTitPorKm.Name = "lblTitPorKm";
            this.lblTitPorKm.Text = "Por cada km adicional  ∂C/∂d";
            this.lblTitPorKm.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left));
            this.lblTitPorKm.TabIndex = 23;
            // 
            // lblPorKm
            // 
            this.lblPorKm.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPorKm.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lblPorKm.Location = new System.Drawing.Point(16, 410);
            this.lblPorKm.Name = "lblPorKm";
            this.lblPorKm.Size = new System.Drawing.Size(196, 20);
            this.lblPorKm.Text = "-";
            this.lblPorKm.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left));
            this.lblPorKm.TabIndex = 24;
            // 
            // lblTitPorKg
            // 
            this.lblTitPorKg.AutoSize = true;
            this.lblTitPorKg.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitPorKg.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblTitPorKg.Location = new System.Drawing.Point(220, 396);
            this.lblTitPorKg.Name = "lblTitPorKg";
            this.lblTitPorKg.Text = "Por cada kg adicional  ∂C/∂w";
            this.lblTitPorKg.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left));
            this.lblTitPorKg.TabIndex = 25;
            // 
            // lblPorKg
            // 
            this.lblPorKg.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPorKg.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lblPorKg.Location = new System.Drawing.Point(220, 410);
            this.lblPorKg.Name = "lblPorKg";
            this.lblPorKg.Size = new System.Drawing.Size(196, 20);
            this.lblPorKg.Text = "-";
            this.lblPorKg.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left));
            this.lblPorKg.TabIndex = 26;
            // 
            // lblNotaEntrega
            // 
            this.lblNotaEntrega.AutoSize = true;
            this.lblNotaEntrega.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNotaEntrega.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblNotaEntrega.Location = new System.Drawing.Point(16, 438);
            this.lblNotaEntrega.Name = "lblNotaEntrega";
            this.lblNotaEntrega.Text = "";
            this.lblNotaEntrega.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left));
            this.lblNotaEntrega.TabIndex = 27;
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
            this.pnlEncabezado.TabIndex = 28;
            // 
            // picIcono
            // 
            this.picIcono.Image = global::SIGLO360.Properties.Resources.pedidos32;
            this.picIcono.Location = new System.Drawing.Point(18, 12);
            this.picIcono.Name = "picIcono";
            this.picIcono.Size = new System.Drawing.Size(32, 32);
            this.picIcono.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.picIcono.TabStop = false;
            this.picIcono.TabIndex = 29;
            // 
            // lblTitulo
            // 
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitulo.ForeColor = System.Drawing.Color.White;
            this.lblTitulo.Location = new System.Drawing.Point(58, 4);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Text = "Pedidos";
            this.lblTitulo.TabIndex = 30;
            // 
            // lblSubtitulo
            // 
            this.lblSubtitulo.AutoSize = true;
            this.lblSubtitulo.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSubtitulo.ForeColor = System.Drawing.Color.FromArgb(169, 180, 207);
            this.lblSubtitulo.Location = new System.Drawing.Point(60, 32);
            this.lblSubtitulo.Name = "lblSubtitulo";
            this.lblSubtitulo.Text = "Entrega en tienda o a domicilio  ·  en la cola van primero los urgentes y, en cada grupo, el más antiguo";
            this.lblSubtitulo.TabIndex = 31;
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
            this.btnCerrar.TabIndex = 32;
            // 
            // toolStrip1
            // 
            this.toolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.btnNuevoPedido,
            this.btnDespachar,
            this.btnEntregado,
            this.btnCancelar,
            this.toolStripSeparator1,
            this.lblFiltro,
            this.cboFiltro});
            this.toolStrip1.BackColor = System.Drawing.Color.White;
            this.toolStrip1.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.toolStrip1.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.toolStrip1.Location = new System.Drawing.Point(0, 0);
            this.toolStrip1.Name = "toolStrip1";
            this.toolStrip1.Padding = new System.Windows.Forms.Padding(8, 2, 8, 2);
            this.toolStrip1.Size = new System.Drawing.Size(1100, 56);
            this.toolStrip1.Text = "toolStrip1";
            this.toolStrip1.TabIndex = 33;
            // 
            // btnNuevoPedido
            // 
            this.btnNuevoPedido.Image = global::SIGLO360.Properties.Resources.nuevo;
            this.btnNuevoPedido.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btnNuevoPedido.Name = "btnNuevoPedido";
            this.btnNuevoPedido.Size = new System.Drawing.Size(64, 49);
            this.btnNuevoPedido.Text = "Nuevo pedido";
            this.btnNuevoPedido.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.btnNuevoPedido.ToolTipText = "Registrar un pedido nuevo";
            this.btnNuevoPedido.Click += new System.EventHandler(this.btnNuevoPedido_Click);
            // 
            // btnDespachar
            // 
            this.btnDespachar.Image = global::SIGLO360.Properties.Resources.despachar;
            this.btnDespachar.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btnDespachar.Name = "btnDespachar";
            this.btnDespachar.Size = new System.Drawing.Size(64, 49);
            this.btnDespachar.Text = "Despachar";
            this.btnDespachar.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.btnDespachar.ToolTipText = "Despachar el pedido seleccionado (en tienda o a domicilio)";
            this.btnDespachar.Click += new System.EventHandler(this.btnDespachar_Click);
            // 
            // btnEntregado
            // 
            this.btnEntregado.Image = global::SIGLO360.Properties.Resources.entregado;
            this.btnEntregado.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btnEntregado.Name = "btnEntregado";
            this.btnEntregado.Size = new System.Drawing.Size(64, 49);
            this.btnEntregado.Text = "Entregado";
            this.btnEntregado.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.btnEntregado.ToolTipText = "Marcar como entregado el pedido seleccionado";
            this.btnEntregado.Click += new System.EventHandler(this.btnEntregado_Click);
            // 
            // btnCancelar
            // 
            this.btnCancelar.Image = global::SIGLO360.Properties.Resources.cancelar;
            this.btnCancelar.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btnCancelar.Name = "btnCancelar";
            this.btnCancelar.Size = new System.Drawing.Size(64, 49);
            this.btnCancelar.Text = "Cancelar";
            this.btnCancelar.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.btnCancelar.ToolTipText = "Cancelar el pedido seleccionado";
            this.btnCancelar.Click += new System.EventHandler(this.btnCancelar_Click);
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(6, 52);
            // 
            // lblFiltro
            // 
            this.lblFiltro.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblFiltro.Name = "lblFiltro";
            this.lblFiltro.Size = new System.Drawing.Size(55, 52);
            this.lblFiltro.Text = "Mostrar:";
            // 
            // cboFiltro
            // 
            this.cboFiltro.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboFiltro.Items.AddRange(new object[] { "Cola de despacho", "Todos", "Pendientes", "Despachados", "Entregados", "Cancelados" });
            this.cboFiltro.Name = "cboFiltro";
            this.cboFiltro.Size = new System.Drawing.Size(160, 52);
            this.cboFiltro.SelectedIndexChanged += new System.EventHandler(this.cboFiltro_SelectedIndexChanged);
            // 
            // FrmPedidos
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(243, 245, 249);
            this.ClientSize = new System.Drawing.Size(1100, 600);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Name = "FrmPedidos";
            this.Text = "Pedidos";
            this.Load += new System.EventHandler(this.FrmPedidos_Load);
            this.Activated += new System.EventHandler(this.FrmPedidos_Activated);
            this.Controls.Add(this.pnlLista);
            this.Controls.Add(this.pnlDetalle);
            this.Controls.Add(this.pnlEncabezado);
            this.Controls.Add(this.toolStrip1);
            this.toolStrip1.ResumeLayout(false);
            this.toolStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picIcono)).EndInit();
            this.pnlEncabezado.ResumeLayout(false);
            this.pnlEncabezado.PerformLayout();
            this.lnEntrega.ResumeLayout(false);
            this.lnEntrega.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvItems)).EndInit();
            this.pnlDetalle.ResumeLayout(false);
            this.pnlDetalle.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPedidos)).EndInit();
            this.pnlLista.ResumeLayout(false);
            this.pnlLista.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnlLista;
        private System.Windows.Forms.Label lblSeccionLista;
        private System.Windows.Forms.Label lblSiguiente;
        private System.Windows.Forms.DataGridView dgvPedidos;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTurno;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPedido;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPrioridad;
        private System.Windows.Forms.DataGridViewTextBoxColumn colFecha;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCliente;
        private System.Windows.Forms.DataGridViewTextBoxColumn colBarrio;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEntrega;
        private System.Windows.Forms.DataGridViewTextBoxColumn colUnidades;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTotal;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEstado;
        private System.Windows.Forms.Panel pnlDetalle;
        private System.Windows.Forms.Label lblSeccionDetalle;
        private System.Windows.Forms.Label lblPedido;
        private System.Windows.Forms.Label lblCliente;
        private System.Windows.Forms.Label lblTelefono;
        private System.Windows.Forms.Label lblDireccion;
        private System.Windows.Forms.Label lblFecha;
        private System.Windows.Forms.Label lblEstado;
        private System.Windows.Forms.DataGridView dgvItems;
        private System.Windows.Forms.DataGridViewTextBoxColumn colProducto;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCantidad;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPesoItem;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPrecioItem;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSubtotal;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.Panel lnEntrega;
        private System.Windows.Forms.Label lblSeccionEntrega;
        private System.Windows.Forms.Label lblModalidad;
        private System.Windows.Forms.Label lblTitDistancia;
        private System.Windows.Forms.Label lblDistancia;
        private System.Windows.Forms.Label lblTitPeso;
        private System.Windows.Forms.Label lblPeso;
        private System.Windows.Forms.Label lblTitCosto;
        private System.Windows.Forms.Label lblCostoDomicilio;
        private System.Windows.Forms.Label lblTitPorKm;
        private System.Windows.Forms.Label lblPorKm;
        private System.Windows.Forms.Label lblTitPorKg;
        private System.Windows.Forms.Label lblPorKg;
        private System.Windows.Forms.Label lblNotaEntrega;
        private System.Windows.Forms.Panel pnlEncabezado;
        private System.Windows.Forms.PictureBox picIcono;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblSubtitulo;
        private System.Windows.Forms.Button btnCerrar;
        private System.Windows.Forms.ToolStrip toolStrip1;
        private System.Windows.Forms.ToolStripButton btnNuevoPedido;
        private System.Windows.Forms.ToolStripButton btnDespachar;
        private System.Windows.Forms.ToolStripButton btnEntregado;
        private System.Windows.Forms.ToolStripButton btnCancelar;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripLabel lblFiltro;
        private System.Windows.Forms.ToolStripComboBox cboFiltro;
    }
}
