namespace SIGLO360.Presentacion
{
    partial class FrmNuevoPedido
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
            this.components = new System.ComponentModel.Container();
            this.pnlCliente = new System.Windows.Forms.Panel();
            this.lblSeccionCliente = new System.Windows.Forms.Label();
            this.lblCliente = new System.Windows.Forms.Label();
            this.txtCliente = new System.Windows.Forms.TextBox();
            this.lblTelefono = new System.Windows.Forms.Label();
            this.txtTelefono = new System.Windows.Forms.TextBox();
            this.lblDireccion = new System.Windows.Forms.Label();
            this.txtDireccion = new System.Windows.Forms.TextBox();
            this.lblBarrio = new System.Windows.Forms.Label();
            this.cboBarrio = new System.Windows.Forms.ComboBox();
            this.lblDistancia = new System.Windows.Forms.Label();
            this.txtDistancia = new System.Windows.Forms.TextBox();
            this.lblNotaDistancia = new System.Windows.Forms.Label();
            this.lnSeparador = new System.Windows.Forms.Panel();
            this.chkUrgente = new System.Windows.Forms.CheckBox();
            this.lblNotaUrgente = new System.Windows.Forms.Label();
            this.pnlProductos = new System.Windows.Forms.Panel();
            this.lblSeccionProductos = new System.Windows.Forms.Label();
            this.cboProducto = new System.Windows.Forms.ComboBox();
            this.lblDisponible = new System.Windows.Forms.Label();
            this.numCantidad = new System.Windows.Forms.NumericUpDown();
            this.btnAgregarItem = new System.Windows.Forms.Button();
            this.btnQuitarItem = new System.Windows.Forms.Button();
            this.dgvItems = new System.Windows.Forms.DataGridView();
            this.colProducto = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCantidad = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPrecio = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSubtotal = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblTotal = new System.Windows.Forms.Label();
            this.btnGuardar = new System.Windows.Forms.Button();
            this.btnCancelar = new System.Windows.Forms.Button();
            this.pnlEncabezado = new System.Windows.Forms.Panel();
            this.picIcono = new System.Windows.Forms.PictureBox();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.lblSubtitulo = new System.Windows.Forms.Label();
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            this.pnlCliente.SuspendLayout();
            this.lnSeparador.SuspendLayout();
            this.pnlProductos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numCantidad)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvItems)).BeginInit();
            this.pnlEncabezado.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picIcono)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlCliente
            // 
            this.pnlCliente.Controls.Add(this.lblSeccionCliente);
            this.pnlCliente.Controls.Add(this.lblCliente);
            this.pnlCliente.Controls.Add(this.txtCliente);
            this.pnlCliente.Controls.Add(this.lblTelefono);
            this.pnlCliente.Controls.Add(this.txtTelefono);
            this.pnlCliente.Controls.Add(this.lblDireccion);
            this.pnlCliente.Controls.Add(this.txtDireccion);
            this.pnlCliente.Controls.Add(this.lblBarrio);
            this.pnlCliente.Controls.Add(this.cboBarrio);
            this.pnlCliente.Controls.Add(this.lblDistancia);
            this.pnlCliente.Controls.Add(this.txtDistancia);
            this.pnlCliente.Controls.Add(this.lblNotaDistancia);
            this.pnlCliente.Controls.Add(this.lnSeparador);
            this.pnlCliente.Controls.Add(this.chkUrgente);
            this.pnlCliente.Controls.Add(this.lblNotaUrgente);
            this.pnlCliente.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left));
            this.pnlCliente.BackColor = System.Drawing.Color.White;
            this.pnlCliente.Location = new System.Drawing.Point(14, 70);
            this.pnlCliente.Name = "pnlCliente";
            this.pnlCliente.Size = new System.Drawing.Size(330, 380);
            this.pnlCliente.TabIndex = 0;
            // 
            // lblSeccionCliente
            // 
            this.lblSeccionCliente.AutoSize = true;
            this.lblSeccionCliente.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSeccionCliente.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lblSeccionCliente.Location = new System.Drawing.Point(16, 12);
            this.lblSeccionCliente.Name = "lblSeccionCliente";
            this.lblSeccionCliente.Text = "Cliente";
            this.lblSeccionCliente.TabIndex = 1;
            // 
            // lblCliente
            // 
            this.lblCliente.AutoSize = true;
            this.lblCliente.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblCliente.Location = new System.Drawing.Point(16, 44);
            this.lblCliente.Name = "lblCliente";
            this.lblCliente.Text = "Nombre";
            this.lblCliente.TabIndex = 2;
            // 
            // txtCliente
            // 
            this.txtCliente.Location = new System.Drawing.Point(16, 64);
            this.txtCliente.MaxLength = 60;
            this.txtCliente.Name = "txtCliente";
            this.txtCliente.Size = new System.Drawing.Size(298, 25);
            this.txtCliente.TabIndex = 3;
            // 
            // lblTelefono
            // 
            this.lblTelefono.AutoSize = true;
            this.lblTelefono.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblTelefono.Location = new System.Drawing.Point(16, 100);
            this.lblTelefono.Name = "lblTelefono";
            this.lblTelefono.Text = "Teléfono";
            this.lblTelefono.TabIndex = 4;
            // 
            // txtTelefono
            // 
            this.txtTelefono.Location = new System.Drawing.Point(16, 120);
            this.txtTelefono.MaxLength = 10;
            this.txtTelefono.Name = "txtTelefono";
            this.txtTelefono.Size = new System.Drawing.Size(160, 25);
            this.txtTelefono.TabIndex = 5;
            // 
            // lblDireccion
            // 
            this.lblDireccion.AutoSize = true;
            this.lblDireccion.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblDireccion.Location = new System.Drawing.Point(16, 156);
            this.lblDireccion.Name = "lblDireccion";
            this.lblDireccion.Text = "Dirección";
            this.lblDireccion.TabIndex = 6;
            // 
            // txtDireccion
            // 
            this.txtDireccion.Location = new System.Drawing.Point(16, 176);
            this.txtDireccion.MaxLength = 60;
            this.txtDireccion.Name = "txtDireccion";
            this.txtDireccion.Size = new System.Drawing.Size(298, 25);
            this.txtDireccion.Leave += new System.EventHandler(this.Direccion_Leave);
            this.txtDireccion.TabIndex = 7;
            // 
            // lblBarrio
            // 
            this.lblBarrio.AutoSize = true;
            this.lblBarrio.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblBarrio.Location = new System.Drawing.Point(16, 212);
            this.lblBarrio.Name = "lblBarrio";
            this.lblBarrio.Text = "Barrio";
            this.lblBarrio.TabIndex = 8;
            // 
            // cboBarrio
            // 
            this.cboBarrio.FormattingEnabled = true;
            this.cboBarrio.Location = new System.Drawing.Point(16, 232);
            this.cboBarrio.Name = "cboBarrio";
            this.cboBarrio.Size = new System.Drawing.Size(200, 25);
            this.cboBarrio.Leave += new System.EventHandler(this.Direccion_Leave);
            this.cboBarrio.TabIndex = 9;
            // 
            // lblDistancia
            // 
            this.lblDistancia.AutoSize = true;
            this.lblDistancia.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblDistancia.Location = new System.Drawing.Point(16, 266);
            this.lblDistancia.Name = "lblDistancia";
            this.lblDistancia.Text = "Distancia desde la tienda (km) - opcional";
            this.lblDistancia.TabIndex = 10;
            // 
            // txtDistancia
            // 
            this.txtDistancia.Location = new System.Drawing.Point(16, 286);
            this.txtDistancia.MaxLength = 8;
            this.txtDistancia.Name = "txtDistancia";
            this.txtDistancia.Size = new System.Drawing.Size(90, 25);
            this.txtDistancia.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtDistancia.TabIndex = 11;
            // 
            // lblNotaDistancia
            // 
            this.lblNotaDistancia.AutoSize = true;
            this.lblNotaDistancia.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNotaDistancia.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblNotaDistancia.Location = new System.Drawing.Point(114, 290);
            this.lblNotaDistancia.Name = "lblNotaDistancia";
            this.lblNotaDistancia.Text = "";
            this.lblNotaDistancia.TabIndex = 12;
            // 
            // lnSeparador
            // 
            this.lnSeparador.BackColor = System.Drawing.Color.FromArgb(225, 230, 238);
            this.lnSeparador.Location = new System.Drawing.Point(16, 322);
            this.lnSeparador.Name = "lnSeparador";
            this.lnSeparador.Size = new System.Drawing.Size(298, 1);
            this.lnSeparador.TabIndex = 13;
            // 
            // chkUrgente
            // 
            this.chkUrgente.AutoSize = true;
            this.chkUrgente.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkUrgente.ForeColor = System.Drawing.Color.FromArgb(185, 28, 28);
            this.chkUrgente.Location = new System.Drawing.Point(16, 332);
            this.chkUrgente.Name = "chkUrgente";
            this.chkUrgente.Text = "Pedido urgente";
            this.chkUrgente.UseVisualStyleBackColor = true;
            this.chkUrgente.TabIndex = 14;
            // 
            // lblNotaUrgente
            // 
            this.lblNotaUrgente.AutoSize = true;
            this.lblNotaUrgente.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNotaUrgente.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblNotaUrgente.Location = new System.Drawing.Point(18, 356);
            this.lblNotaUrgente.Name = "lblNotaUrgente";
            this.lblNotaUrgente.Text = "Los urgentes pasan adelante en la cola de despacho.";
            this.lblNotaUrgente.TabIndex = 15;
            // 
            // pnlProductos
            // 
            this.pnlProductos.Controls.Add(this.lblSeccionProductos);
            this.pnlProductos.Controls.Add(this.cboProducto);
            this.pnlProductos.Controls.Add(this.lblDisponible);
            this.pnlProductos.Controls.Add(this.numCantidad);
            this.pnlProductos.Controls.Add(this.btnAgregarItem);
            this.pnlProductos.Controls.Add(this.btnQuitarItem);
            this.pnlProductos.Controls.Add(this.dgvItems);
            this.pnlProductos.Controls.Add(this.lblTotal);
            this.pnlProductos.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left));
            this.pnlProductos.BackColor = System.Drawing.Color.White;
            this.pnlProductos.Location = new System.Drawing.Point(356, 70);
            this.pnlProductos.Name = "pnlProductos";
            this.pnlProductos.Size = new System.Drawing.Size(390, 380);
            this.pnlProductos.TabIndex = 16;
            // 
            // lblSeccionProductos
            // 
            this.lblSeccionProductos.AutoSize = true;
            this.lblSeccionProductos.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSeccionProductos.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lblSeccionProductos.Location = new System.Drawing.Point(16, 12);
            this.lblSeccionProductos.Name = "lblSeccionProductos";
            this.lblSeccionProductos.Text = "Productos";
            this.lblSeccionProductos.TabIndex = 17;
            // 
            // cboProducto
            // 
            this.cboProducto.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboProducto.FormattingEnabled = true;
            this.cboProducto.Location = new System.Drawing.Point(16, 44);
            this.cboProducto.Name = "cboProducto";
            this.cboProducto.Size = new System.Drawing.Size(358, 25);
            this.cboProducto.SelectedIndexChanged += new System.EventHandler(this.cboProducto_SelectedIndexChanged);
            this.cboProducto.TabIndex = 18;
            // 
            // lblDisponible
            // 
            this.lblDisponible.AutoSize = true;
            this.lblDisponible.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDisponible.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblDisponible.Location = new System.Drawing.Point(18, 74);
            this.lblDisponible.Name = "lblDisponible";
            this.lblDisponible.Text = "";
            this.lblDisponible.TabIndex = 19;
            // 
            // numCantidad
            // 
            this.numCantidad.Location = new System.Drawing.Point(16, 98);
            this.numCantidad.Maximum = new decimal(new int[] { 1000, 0, 0, 0});
            this.numCantidad.Minimum = new decimal(new int[] { 1, 0, 0, 0});
            this.numCantidad.Name = "numCantidad";
            this.numCantidad.Size = new System.Drawing.Size(80, 25);
            this.numCantidad.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.numCantidad.ThousandsSeparator = true;
            this.numCantidad.Value = new decimal(new int[] { 1, 0, 0, 0});
            this.numCantidad.TabIndex = 20;
            // 
            // btnAgregarItem
            // 
            this.btnAgregarItem.BackColor = System.Drawing.Color.White;
            this.btnAgregarItem.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAgregarItem.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAgregarItem.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAgregarItem.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.btnAgregarItem.Image = global::SIGLO360.Properties.Resources.agregar;
            this.btnAgregarItem.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnAgregarItem.Location = new System.Drawing.Point(106, 95);
            this.btnAgregarItem.Name = "btnAgregarItem";
            this.btnAgregarItem.Size = new System.Drawing.Size(120, 32);
            this.btnAgregarItem.Text = "Agregar";
            this.btnAgregarItem.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnAgregarItem.UseVisualStyleBackColor = false;
            this.btnAgregarItem.Click += new System.EventHandler(this.btnAgregarItem_Click);
            this.btnAgregarItem.TabIndex = 21;
            // 
            // btnQuitarItem
            // 
            this.btnQuitarItem.BackColor = System.Drawing.Color.White;
            this.btnQuitarItem.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnQuitarItem.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnQuitarItem.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnQuitarItem.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.btnQuitarItem.Image = global::SIGLO360.Properties.Resources.eliminar;
            this.btnQuitarItem.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnQuitarItem.Location = new System.Drawing.Point(236, 95);
            this.btnQuitarItem.Name = "btnQuitarItem";
            this.btnQuitarItem.Size = new System.Drawing.Size(138, 32);
            this.btnQuitarItem.Text = "Quitar";
            this.btnQuitarItem.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnQuitarItem.UseVisualStyleBackColor = false;
            this.btnQuitarItem.Click += new System.EventHandler(this.btnQuitarItem_Click);
            this.btnQuitarItem.TabIndex = 22;
            // 
            // dgvItems
            // 
            this.dgvItems.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colProducto,
            this.colCantidad,
            this.colPrecio,
            this.colSubtotal});
            this.dgvItems.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right));
            this.dgvItems.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvItems.Location = new System.Drawing.Point(16, 138);
            this.dgvItems.Name = "dgvItems";
            this.dgvItems.Size = new System.Drawing.Size(358, 194);
            this.dgvItems.TabIndex = 23;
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
            this.colCantidad.FillWeight = 50F;
            this.colCantidad.HeaderText = "Cant.";
            this.colCantidad.Name = "colCantidad";
            this.colCantidad.ReadOnly = true;
            // 
            // colPrecio
            // 
            this.colPrecio.FillWeight = 70F;
            this.colPrecio.HeaderText = "Precio";
            this.colPrecio.Name = "colPrecio";
            this.colPrecio.ReadOnly = true;
            // 
            // colSubtotal
            // 
            this.colSubtotal.FillWeight = 80F;
            this.colSubtotal.HeaderText = "Subtotal";
            this.colSubtotal.Name = "colSubtotal";
            this.colSubtotal.ReadOnly = true;
            // 
            // lblTotal
            // 
            this.lblTotal.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotal.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lblTotal.Location = new System.Drawing.Point(16, 340);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Size = new System.Drawing.Size(358, 28);
            this.lblTotal.Text = "Total: $ 0";
            this.lblTotal.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblTotal.TabIndex = 24;
            // 
            // btnGuardar
            // 
            this.btnGuardar.BackColor = System.Drawing.Color.FromArgb(42, 120, 214);
            this.btnGuardar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnGuardar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGuardar.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnGuardar.ForeColor = System.Drawing.Color.White;
            this.btnGuardar.Image = global::SIGLO360.Properties.Resources.guardar;
            this.btnGuardar.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnGuardar.Location = new System.Drawing.Point(470, 462);
            this.btnGuardar.Name = "btnGuardar";
            this.btnGuardar.Size = new System.Drawing.Size(150, 32);
            this.btnGuardar.Text = "Guardar pedido";
            this.btnGuardar.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnGuardar.UseVisualStyleBackColor = false;
            this.btnGuardar.Click += new System.EventHandler(this.btnGuardar_Click);
            this.btnGuardar.TabIndex = 25;
            // 
            // btnCancelar
            // 
            this.btnCancelar.BackColor = System.Drawing.Color.White;
            this.btnCancelar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCancelar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancelar.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCancelar.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.btnCancelar.Image = global::SIGLO360.Properties.Resources.cancelar;
            this.btnCancelar.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnCancelar.Location = new System.Drawing.Point(626, 462);
            this.btnCancelar.Name = "btnCancelar";
            this.btnCancelar.Size = new System.Drawing.Size(120, 32);
            this.btnCancelar.Text = "Cancelar";
            this.btnCancelar.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnCancelar.UseVisualStyleBackColor = false;
            this.btnCancelar.Click += new System.EventHandler(this.btnCancelar_Click);
            this.btnCancelar.TabIndex = 26;
            // 
            // pnlEncabezado
            // 
            this.pnlEncabezado.Controls.Add(this.picIcono);
            this.pnlEncabezado.Controls.Add(this.lblTitulo);
            this.pnlEncabezado.Controls.Add(this.lblSubtitulo);
            this.pnlEncabezado.BackColor = System.Drawing.Color.FromArgb(31, 42, 68);
            this.pnlEncabezado.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlEncabezado.Location = new System.Drawing.Point(0, 0);
            this.pnlEncabezado.Name = "pnlEncabezado";
            this.pnlEncabezado.Size = new System.Drawing.Size(1100, 56);
            this.pnlEncabezado.TabIndex = 27;
            // 
            // picIcono
            // 
            this.picIcono.Image = global::SIGLO360.Properties.Resources.pedidos32;
            this.picIcono.Location = new System.Drawing.Point(18, 12);
            this.picIcono.Name = "picIcono";
            this.picIcono.Size = new System.Drawing.Size(32, 32);
            this.picIcono.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.picIcono.TabStop = false;
            this.picIcono.TabIndex = 28;
            // 
            // lblTitulo
            // 
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitulo.ForeColor = System.Drawing.Color.White;
            this.lblTitulo.Location = new System.Drawing.Point(58, 4);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Text = "Nuevo pedido";
            this.lblTitulo.TabIndex = 29;
            // 
            // lblSubtitulo
            // 
            this.lblSubtitulo.AutoSize = true;
            this.lblSubtitulo.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSubtitulo.ForeColor = System.Drawing.Color.FromArgb(169, 180, 207);
            this.lblSubtitulo.Location = new System.Drawing.Point(60, 32);
            this.lblSubtitulo.Name = "lblSubtitulo";
            this.lblSubtitulo.Text = "Datos del cliente y productos del domicilio";
            this.lblSubtitulo.TabIndex = 30;
            // 
            // errorProvider1
            // 
            this.errorProvider1.BlinkStyle = System.Windows.Forms.ErrorBlinkStyle.NeverBlink;
            this.errorProvider1.ContainerControl = this;
            // 
            // FrmNuevoPedido
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(243, 245, 249);
            this.ClientSize = new System.Drawing.Size(760, 508);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Name = "FrmNuevoPedido";
            this.Text = "Nuevo pedido";
            this.CancelButton = this.btnCancelar;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Load += new System.EventHandler(this.FrmNuevoPedido_Load);
            this.Controls.Add(this.pnlCliente);
            this.Controls.Add(this.pnlProductos);
            this.Controls.Add(this.btnGuardar);
            this.Controls.Add(this.btnCancelar);
            this.Controls.Add(this.pnlEncabezado);
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picIcono)).EndInit();
            this.pnlEncabezado.ResumeLayout(false);
            this.pnlEncabezado.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvItems)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numCantidad)).EndInit();
            this.pnlProductos.ResumeLayout(false);
            this.pnlProductos.PerformLayout();
            this.lnSeparador.ResumeLayout(false);
            this.lnSeparador.PerformLayout();
            this.pnlCliente.ResumeLayout(false);
            this.pnlCliente.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnlCliente;
        private System.Windows.Forms.Label lblSeccionCliente;
        private System.Windows.Forms.Label lblCliente;
        private System.Windows.Forms.TextBox txtCliente;
        private System.Windows.Forms.Label lblTelefono;
        private System.Windows.Forms.TextBox txtTelefono;
        private System.Windows.Forms.Label lblDireccion;
        private System.Windows.Forms.TextBox txtDireccion;
        private System.Windows.Forms.Label lblBarrio;
        private System.Windows.Forms.ComboBox cboBarrio;
        private System.Windows.Forms.Label lblDistancia;
        private System.Windows.Forms.TextBox txtDistancia;
        private System.Windows.Forms.Label lblNotaDistancia;
        private System.Windows.Forms.Panel lnSeparador;
        private System.Windows.Forms.CheckBox chkUrgente;
        private System.Windows.Forms.Label lblNotaUrgente;
        private System.Windows.Forms.Panel pnlProductos;
        private System.Windows.Forms.Label lblSeccionProductos;
        private System.Windows.Forms.ComboBox cboProducto;
        private System.Windows.Forms.Label lblDisponible;
        private System.Windows.Forms.NumericUpDown numCantidad;
        private System.Windows.Forms.Button btnAgregarItem;
        private System.Windows.Forms.Button btnQuitarItem;
        private System.Windows.Forms.DataGridView dgvItems;
        private System.Windows.Forms.DataGridViewTextBoxColumn colProducto;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCantidad;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPrecio;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSubtotal;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.Button btnGuardar;
        private System.Windows.Forms.Button btnCancelar;
        private System.Windows.Forms.Panel pnlEncabezado;
        private System.Windows.Forms.PictureBox picIcono;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblSubtitulo;
        private System.Windows.Forms.ErrorProvider errorProvider1;
    }
}
