namespace SIGLO360.Presentacion
{
    partial class FrmInventario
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
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.pnlEncabezado = new System.Windows.Forms.Panel();
            this.picIcono = new System.Windows.Forms.PictureBox();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.lblSubtitulo = new System.Windows.Forms.Label();
            this.btnCerrar = new System.Windows.Forms.Button();
            this.toolStrip1 = new System.Windows.Forms.ToolStrip();
            this.lblMostrar = new System.Windows.Forms.ToolStripLabel();
            this.cboMostrar = new System.Windows.Forms.ToolStripComboBox();
            this.tlpResumen = new System.Windows.Forms.TableLayoutPanel();
            this.pnlTarjetaBodega = new System.Windows.Forms.Panel();
            this.pnlColorBodega = new System.Windows.Forms.Panel();
            this.lblTitBodega = new System.Windows.Forms.Label();
            this.lblValorBodega = new System.Windows.Forms.Label();
            this.pnlTarjetaDisponibles = new System.Windows.Forms.Panel();
            this.pnlColorDisponibles = new System.Windows.Forms.Panel();
            this.lblTitDisponibles = new System.Windows.Forms.Label();
            this.lblValorDisponibles = new System.Windows.Forms.Label();
            this.pnlTarjetaValor = new System.Windows.Forms.Panel();
            this.pnlColorValor = new System.Windows.Forms.Panel();
            this.lblTitValor = new System.Windows.Forms.Label();
            this.lblValorInventario = new System.Windows.Forms.Label();
            this.pnlTarjetaAlertas = new System.Windows.Forms.Panel();
            this.pnlColorAlertas = new System.Windows.Forms.Panel();
            this.lblTitAlertas = new System.Windows.Forms.Label();
            this.lblValorAlertas = new System.Windows.Forms.Label();
            this.pnlLista = new System.Windows.Forms.Panel();
            this.lblSeccionLista = new System.Windows.Forms.Label();
            this.lblConteo = new System.Windows.Forms.Label();
            this.lblBuscar = new System.Windows.Forms.Label();
            this.txtBuscar = new System.Windows.Forms.TextBox();
            this.dgvInventario = new System.Windows.Forms.DataGridView();
            this.colCodigo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colProducto = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colZona = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colFisico = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colApartado = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colVencido = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDisponible = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMinimo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colProximo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colEstado = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlLotes = new System.Windows.Forms.Panel();
            this.lblSeccionLotes = new System.Windows.Forms.Label();
            this.btnBajaLote = new System.Windows.Forms.Button();
            this.dgvLotes = new System.Windows.Forms.DataGridView();
            this.colLote = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colUnidadesLote = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colVenceLote = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colEstadoLote = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colIngresoLote = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlEntrada = new System.Windows.Forms.Panel();
            this.lblSeccionEntrada = new System.Windows.Forms.Label();
            this.lblProductoEntrada = new System.Windows.Forms.Label();
            this.lblEntrada = new System.Windows.Forms.Label();
            this.numEntrada = new System.Windows.Forms.NumericUpDown();
            this.lblVenceEntrada = new System.Windows.Forms.Label();
            this.dtpVenceEntrada = new System.Windows.Forms.DateTimePicker();
            this.btnIngresar = new System.Windows.Forms.Button();
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            this.pnlEncabezado.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picIcono)).BeginInit();
            this.toolStrip1.SuspendLayout();
            this.tlpResumen.SuspendLayout();
            this.pnlTarjetaBodega.SuspendLayout();
            this.pnlTarjetaDisponibles.SuspendLayout();
            this.pnlTarjetaValor.SuspendLayout();
            this.pnlTarjetaAlertas.SuspendLayout();
            this.pnlLista.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvInventario)).BeginInit();
            this.pnlLotes.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLotes)).BeginInit();
            this.pnlEntrada.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numEntrada)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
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
            this.picIcono.Image = global::SIGLO360.Properties.Resources.inventario32;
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
            this.lblTitulo.Text = "Inventario";
            this.lblTitulo.TabIndex = 1;
            //
            // lblSubtitulo
            //
            this.lblSubtitulo.AutoSize = true;
            this.lblSubtitulo.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSubtitulo.ForeColor = System.Drawing.Color.FromArgb(169, 180, 207);
            this.lblSubtitulo.Location = new System.Drawing.Point(60, 32);
            this.lblSubtitulo.Name = "lblSubtitulo";
            this.lblSubtitulo.Text = "Lo que hay en bodega y lo que se puede vender  ·  lotes, entradas de mercancía y bajas";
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
            this.lblMostrar,
            this.cboMostrar});
            this.toolStrip1.BackColor = System.Drawing.Color.White;
            this.toolStrip1.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.toolStrip1.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.toolStrip1.Location = new System.Drawing.Point(0, 56);
            this.toolStrip1.Name = "toolStrip1";
            this.toolStrip1.Padding = new System.Windows.Forms.Padding(12, 2, 8, 2);
            this.toolStrip1.Size = new System.Drawing.Size(1100, 56);
            this.toolStrip1.Text = "toolStrip1";
            this.toolStrip1.TabIndex = 1;
            //
            // lblMostrar
            //
            this.lblMostrar.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblMostrar.Name = "lblMostrar";
            this.lblMostrar.Size = new System.Drawing.Size(58, 52);
            this.lblMostrar.Text = "Mostrar:";
            //
            // cboMostrar
            //
            this.cboMostrar.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboMostrar.Items.AddRange(new object[] { "Todos los productos", "Disponibles para vender", "Stock bajo", "Agotados o sin disponible", "Vencidos o por vencer" });
            this.cboMostrar.Name = "cboMostrar";
            this.cboMostrar.Size = new System.Drawing.Size(220, 52);
            this.cboMostrar.SelectedIndexChanged += new System.EventHandler(this.cboMostrar_SelectedIndexChanged);
            //
            // tlpResumen
            //
            this.tlpResumen.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right));
            this.tlpResumen.BackColor = System.Drawing.Color.Transparent;
            this.tlpResumen.ColumnCount = 4;
            this.tlpResumen.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpResumen.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpResumen.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpResumen.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpResumen.Controls.Add(this.pnlTarjetaBodega, 0, 0);
            this.tlpResumen.Controls.Add(this.pnlTarjetaDisponibles, 1, 0);
            this.tlpResumen.Controls.Add(this.pnlTarjetaValor, 2, 0);
            this.tlpResumen.Controls.Add(this.pnlTarjetaAlertas, 3, 0);
            this.tlpResumen.Location = new System.Drawing.Point(14, 124);
            this.tlpResumen.Name = "tlpResumen";
            this.tlpResumen.RowCount = 1;
            this.tlpResumen.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpResumen.Size = new System.Drawing.Size(1072, 66);
            this.tlpResumen.TabIndex = 2;
            //
            // pnlTarjetaBodega
            //
            this.pnlTarjetaBodega.BackColor = System.Drawing.Color.White;
            this.pnlTarjetaBodega.Controls.Add(this.lblTitBodega);
            this.pnlTarjetaBodega.Controls.Add(this.lblValorBodega);
            this.pnlTarjetaBodega.Controls.Add(this.pnlColorBodega);
            this.pnlTarjetaBodega.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlTarjetaBodega.Margin = new System.Windows.Forms.Padding(0, 0, 9, 0);
            this.pnlTarjetaBodega.Name = "pnlTarjetaBodega";
            this.pnlTarjetaBodega.TabIndex = 0;
            //
            // pnlColorBodega
            //
            this.pnlColorBodega.BackColor = System.Drawing.Color.FromArgb(42, 120, 214);
            this.pnlColorBodega.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlColorBodega.Name = "pnlColorBodega";
            this.pnlColorBodega.Size = new System.Drawing.Size(5, 66);
            this.pnlColorBodega.TabIndex = 0;
            //
            // lblTitBodega
            //
            this.lblTitBodega.AutoSize = true;
            this.lblTitBodega.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitBodega.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblTitBodega.Location = new System.Drawing.Point(18, 9);
            this.lblTitBodega.Name = "lblTitBodega";
            this.lblTitBodega.Text = "Unidades en bodega";
            this.lblTitBodega.TabIndex = 1;
            //
            // lblValorBodega
            //
            this.lblValorBodega.AutoSize = true;
            this.lblValorBodega.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblValorBodega.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lblValorBodega.Location = new System.Drawing.Point(16, 26);
            this.lblValorBodega.Name = "lblValorBodega";
            this.lblValorBodega.Text = "0";
            this.lblValorBodega.TabIndex = 2;
            //
            // pnlTarjetaDisponibles
            //
            this.pnlTarjetaDisponibles.BackColor = System.Drawing.Color.White;
            this.pnlTarjetaDisponibles.Controls.Add(this.lblTitDisponibles);
            this.pnlTarjetaDisponibles.Controls.Add(this.lblValorDisponibles);
            this.pnlTarjetaDisponibles.Controls.Add(this.pnlColorDisponibles);
            this.pnlTarjetaDisponibles.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlTarjetaDisponibles.Margin = new System.Windows.Forms.Padding(3, 0, 6, 0);
            this.pnlTarjetaDisponibles.Name = "pnlTarjetaDisponibles";
            this.pnlTarjetaDisponibles.TabIndex = 1;
            //
            // pnlColorDisponibles
            //
            this.pnlColorDisponibles.BackColor = System.Drawing.Color.FromArgb(21, 128, 61);
            this.pnlColorDisponibles.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlColorDisponibles.Name = "pnlColorDisponibles";
            this.pnlColorDisponibles.Size = new System.Drawing.Size(5, 66);
            this.pnlColorDisponibles.TabIndex = 0;
            //
            // lblTitDisponibles
            //
            this.lblTitDisponibles.AutoSize = true;
            this.lblTitDisponibles.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitDisponibles.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblTitDisponibles.Location = new System.Drawing.Point(18, 9);
            this.lblTitDisponibles.Name = "lblTitDisponibles";
            this.lblTitDisponibles.Text = "Disponibles para vender";
            this.lblTitDisponibles.TabIndex = 1;
            //
            // lblValorDisponibles
            //
            this.lblValorDisponibles.AutoSize = true;
            this.lblValorDisponibles.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblValorDisponibles.ForeColor = System.Drawing.Color.FromArgb(21, 128, 61);
            this.lblValorDisponibles.Location = new System.Drawing.Point(16, 26);
            this.lblValorDisponibles.Name = "lblValorDisponibles";
            this.lblValorDisponibles.Text = "0";
            this.lblValorDisponibles.TabIndex = 2;
            //
            // pnlTarjetaValor
            //
            this.pnlTarjetaValor.BackColor = System.Drawing.Color.White;
            this.pnlTarjetaValor.Controls.Add(this.lblTitValor);
            this.pnlTarjetaValor.Controls.Add(this.lblValorInventario);
            this.pnlTarjetaValor.Controls.Add(this.pnlColorValor);
            this.pnlTarjetaValor.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlTarjetaValor.Margin = new System.Windows.Forms.Padding(6, 0, 3, 0);
            this.pnlTarjetaValor.Name = "pnlTarjetaValor";
            this.pnlTarjetaValor.TabIndex = 2;
            //
            // pnlColorValor
            //
            this.pnlColorValor.BackColor = System.Drawing.Color.FromArgb(124, 58, 237);
            this.pnlColorValor.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlColorValor.Name = "pnlColorValor";
            this.pnlColorValor.Size = new System.Drawing.Size(5, 66);
            this.pnlColorValor.TabIndex = 0;
            //
            // lblTitValor
            //
            this.lblTitValor.AutoSize = true;
            this.lblTitValor.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitValor.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblTitValor.Location = new System.Drawing.Point(18, 9);
            this.lblTitValor.Name = "lblTitValor";
            this.lblTitValor.Text = "Valor del inventario";
            this.lblTitValor.TabIndex = 1;
            //
            // lblValorInventario
            //
            this.lblValorInventario.AutoSize = true;
            this.lblValorInventario.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblValorInventario.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lblValorInventario.Location = new System.Drawing.Point(16, 26);
            this.lblValorInventario.Name = "lblValorInventario";
            this.lblValorInventario.Text = "$ 0";
            this.lblValorInventario.TabIndex = 2;
            //
            // pnlTarjetaAlertas
            //
            this.pnlTarjetaAlertas.BackColor = System.Drawing.Color.White;
            this.pnlTarjetaAlertas.Controls.Add(this.lblTitAlertas);
            this.pnlTarjetaAlertas.Controls.Add(this.lblValorAlertas);
            this.pnlTarjetaAlertas.Controls.Add(this.pnlColorAlertas);
            this.pnlTarjetaAlertas.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlTarjetaAlertas.Margin = new System.Windows.Forms.Padding(9, 0, 0, 0);
            this.pnlTarjetaAlertas.Name = "pnlTarjetaAlertas";
            this.pnlTarjetaAlertas.TabIndex = 3;
            //
            // pnlColorAlertas
            //
            this.pnlColorAlertas.BackColor = System.Drawing.Color.FromArgb(217, 119, 6);
            this.pnlColorAlertas.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlColorAlertas.Name = "pnlColorAlertas";
            this.pnlColorAlertas.Size = new System.Drawing.Size(5, 66);
            this.pnlColorAlertas.TabIndex = 0;
            //
            // lblTitAlertas
            //
            this.lblTitAlertas.AutoSize = true;
            this.lblTitAlertas.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitAlertas.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblTitAlertas.Location = new System.Drawing.Point(18, 9);
            this.lblTitAlertas.Name = "lblTitAlertas";
            this.lblTitAlertas.Text = "Productos con alerta";
            this.lblTitAlertas.TabIndex = 1;
            //
            // lblValorAlertas
            //
            this.lblValorAlertas.AutoSize = true;
            this.lblValorAlertas.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblValorAlertas.ForeColor = System.Drawing.Color.FromArgb(180, 83, 9);
            this.lblValorAlertas.Location = new System.Drawing.Point(16, 26);
            this.lblValorAlertas.Name = "lblValorAlertas";
            this.lblValorAlertas.Text = "0";
            this.lblValorAlertas.TabIndex = 2;
            //
            // pnlLista
            //
            this.pnlLista.Controls.Add(this.lblSeccionLista);
            this.pnlLista.Controls.Add(this.lblConteo);
            this.pnlLista.Controls.Add(this.lblBuscar);
            this.pnlLista.Controls.Add(this.txtBuscar);
            this.pnlLista.Controls.Add(this.dgvInventario);
            this.pnlLista.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right));
            this.pnlLista.BackColor = System.Drawing.Color.White;
            this.pnlLista.Location = new System.Drawing.Point(14, 202);
            this.pnlLista.Name = "pnlLista";
            this.pnlLista.Size = new System.Drawing.Size(1072, 230);
            this.pnlLista.TabIndex = 3;
            //
            // lblSeccionLista
            //
            this.lblSeccionLista.AutoSize = true;
            this.lblSeccionLista.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSeccionLista.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lblSeccionLista.Location = new System.Drawing.Point(16, 12);
            this.lblSeccionLista.Name = "lblSeccionLista";
            this.lblSeccionLista.Text = "Existencias por producto";
            this.lblSeccionLista.TabIndex = 0;
            //
            // lblConteo
            //
            this.lblConteo.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblConteo.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblConteo.Location = new System.Drawing.Point(214, 15);
            this.lblConteo.Name = "lblConteo";
            this.lblConteo.Size = new System.Drawing.Size(220, 20);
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
            this.lblBuscar.TabIndex = 2;
            //
            // txtBuscar
            //
            this.txtBuscar.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right));
            this.txtBuscar.Location = new System.Drawing.Point(816, 12);
            this.txtBuscar.Name = "txtBuscar";
            this.txtBuscar.Size = new System.Drawing.Size(240, 25);
            this.txtBuscar.TabIndex = 3;
            this.txtBuscar.TextChanged += new System.EventHandler(this.txtBuscar_TextChanged);
            //
            // dgvInventario
            //
            this.dgvInventario.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colCodigo,
            this.colProducto,
            this.colZona,
            this.colFisico,
            this.colApartado,
            this.colVencido,
            this.colDisponible,
            this.colMinimo,
            this.colProximo,
            this.colEstado});
            this.dgvInventario.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right));
            this.dgvInventario.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvInventario.Location = new System.Drawing.Point(16, 44);
            this.dgvInventario.Name = "dgvInventario";
            this.dgvInventario.Size = new System.Drawing.Size(1040, 172);
            this.dgvInventario.SelectionChanged += new System.EventHandler(this.dgvInventario_SelectionChanged);
            this.dgvInventario.TabIndex = 4;
            //
            // colCodigo
            //
            this.colCodigo.FillWeight = 55F;
            this.colCodigo.HeaderText = "Código";
            this.colCodigo.Name = "colCodigo";
            this.colCodigo.ReadOnly = true;
            //
            // colProducto
            //
            this.colProducto.FillWeight = 150F;
            this.colProducto.HeaderText = "Producto";
            this.colProducto.Name = "colProducto";
            this.colProducto.ReadOnly = true;
            //
            // colZona
            //
            this.colZona.FillWeight = 85F;
            this.colZona.HeaderText = "Zona";
            this.colZona.Name = "colZona";
            this.colZona.ReadOnly = true;
            //
            // colFisico
            //
            this.colFisico.FillWeight = 70F;
            this.colFisico.HeaderText = "En bodega";
            this.colFisico.Name = "colFisico";
            this.colFisico.ReadOnly = true;
            //
            // colApartado
            //
            this.colApartado.FillWeight = 70F;
            this.colApartado.HeaderText = "Apartado";
            this.colApartado.Name = "colApartado";
            this.colApartado.ReadOnly = true;
            //
            // colVencido
            //
            this.colVencido.FillWeight = 62F;
            this.colVencido.HeaderText = "Vencido";
            this.colVencido.Name = "colVencido";
            this.colVencido.ReadOnly = true;
            //
            // colDisponible
            //
            this.colDisponible.FillWeight = 75F;
            this.colDisponible.HeaderText = "Disponible";
            this.colDisponible.Name = "colDisponible";
            this.colDisponible.ReadOnly = true;
            //
            // colMinimo
            //
            this.colMinimo.FillWeight = 58F;
            this.colMinimo.HeaderText = "Mínimo";
            this.colMinimo.Name = "colMinimo";
            this.colMinimo.ReadOnly = true;
            //
            // colProximo
            //
            this.colProximo.FillWeight = 82F;
            this.colProximo.HeaderText = "Próx. vence";
            this.colProximo.Name = "colProximo";
            this.colProximo.ReadOnly = true;
            //
            // colEstado
            //
            this.colEstado.FillWeight = 90F;
            this.colEstado.HeaderText = "Estado";
            this.colEstado.Name = "colEstado";
            this.colEstado.ReadOnly = true;
            //
            // pnlLotes
            //
            this.pnlLotes.Controls.Add(this.lblSeccionLotes);
            this.pnlLotes.Controls.Add(this.btnBajaLote);
            this.pnlLotes.Controls.Add(this.dgvLotes);
            this.pnlLotes.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right));
            this.pnlLotes.BackColor = System.Drawing.Color.White;
            this.pnlLotes.Location = new System.Drawing.Point(14, 444);
            this.pnlLotes.Name = "pnlLotes";
            this.pnlLotes.Size = new System.Drawing.Size(700, 144);
            this.pnlLotes.TabIndex = 4;
            //
            // lblSeccionLotes
            //
            this.lblSeccionLotes.AutoSize = true;
            this.lblSeccionLotes.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSeccionLotes.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lblSeccionLotes.Location = new System.Drawing.Point(16, 12);
            this.lblSeccionLotes.Name = "lblSeccionLotes";
            this.lblSeccionLotes.Text = "Lotes";
            this.lblSeccionLotes.TabIndex = 0;
            //
            // btnBajaLote
            //
            this.btnBajaLote.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right));
            this.btnBajaLote.BackColor = System.Drawing.Color.White;
            this.btnBajaLote.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBajaLote.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBajaLote.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBajaLote.ForeColor = System.Drawing.Color.FromArgb(185, 28, 28);
            this.btnBajaLote.Image = global::SIGLO360.Properties.Resources.eliminar;
            this.btnBajaLote.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnBajaLote.Location = new System.Drawing.Point(534, 8);
            this.btnBajaLote.Name = "btnBajaLote";
            this.btnBajaLote.Size = new System.Drawing.Size(150, 30);
            this.btnBajaLote.Text = "Dar de baja lote";
            this.btnBajaLote.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnBajaLote.UseVisualStyleBackColor = false;
            this.btnBajaLote.Click += new System.EventHandler(this.btnBajaLote_Click);
            this.btnBajaLote.TabIndex = 1;
            //
            // dgvLotes
            //
            this.dgvLotes.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colLote,
            this.colUnidadesLote,
            this.colVenceLote,
            this.colEstadoLote,
            this.colIngresoLote});
            this.dgvLotes.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right));
            this.dgvLotes.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvLotes.Location = new System.Drawing.Point(16, 44);
            this.dgvLotes.Name = "dgvLotes";
            this.dgvLotes.Size = new System.Drawing.Size(668, 88);
            this.dgvLotes.TabIndex = 2;
            //
            // colLote
            //
            this.colLote.FillWeight = 60F;
            this.colLote.HeaderText = "Lote";
            this.colLote.Name = "colLote";
            this.colLote.ReadOnly = true;
            //
            // colUnidadesLote
            //
            this.colUnidadesLote.FillWeight = 65F;
            this.colUnidadesLote.HeaderText = "Unidades";
            this.colUnidadesLote.Name = "colUnidadesLote";
            this.colUnidadesLote.ReadOnly = true;
            //
            // colVenceLote
            //
            this.colVenceLote.FillWeight = 75F;
            this.colVenceLote.HeaderText = "Vence";
            this.colVenceLote.Name = "colVenceLote";
            this.colVenceLote.ReadOnly = true;
            //
            // colEstadoLote
            //
            this.colEstadoLote.FillWeight = 115F;
            this.colEstadoLote.HeaderText = "Estado";
            this.colEstadoLote.Name = "colEstadoLote";
            this.colEstadoLote.ReadOnly = true;
            //
            // colIngresoLote
            //
            this.colIngresoLote.FillWeight = 75F;
            this.colIngresoLote.HeaderText = "Ingresó";
            this.colIngresoLote.Name = "colIngresoLote";
            this.colIngresoLote.ReadOnly = true;
            //
            // pnlEntrada
            //
            this.pnlEntrada.Controls.Add(this.lblSeccionEntrada);
            this.pnlEntrada.Controls.Add(this.lblProductoEntrada);
            this.pnlEntrada.Controls.Add(this.lblEntrada);
            this.pnlEntrada.Controls.Add(this.numEntrada);
            this.pnlEntrada.Controls.Add(this.lblVenceEntrada);
            this.pnlEntrada.Controls.Add(this.dtpVenceEntrada);
            this.pnlEntrada.Controls.Add(this.btnIngresar);
            this.pnlEntrada.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right));
            this.pnlEntrada.BackColor = System.Drawing.Color.White;
            this.pnlEntrada.Location = new System.Drawing.Point(726, 444);
            this.pnlEntrada.Name = "pnlEntrada";
            this.pnlEntrada.Size = new System.Drawing.Size(360, 144);
            this.pnlEntrada.TabIndex = 5;
            //
            // lblSeccionEntrada
            //
            this.lblSeccionEntrada.AutoSize = true;
            this.lblSeccionEntrada.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSeccionEntrada.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lblSeccionEntrada.Location = new System.Drawing.Point(16, 12);
            this.lblSeccionEntrada.Name = "lblSeccionEntrada";
            this.lblSeccionEntrada.Text = "Entrada de mercancía (lote nuevo)";
            this.lblSeccionEntrada.TabIndex = 0;
            //
            // lblProductoEntrada
            //
            this.lblProductoEntrada.AutoEllipsis = true;
            this.lblProductoEntrada.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblProductoEntrada.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblProductoEntrada.Location = new System.Drawing.Point(16, 38);
            this.lblProductoEntrada.Name = "lblProductoEntrada";
            this.lblProductoEntrada.Size = new System.Drawing.Size(328, 20);
            this.lblProductoEntrada.Text = "";
            this.lblProductoEntrada.TabIndex = 1;
            //
            // lblEntrada
            //
            this.lblEntrada.AutoSize = true;
            this.lblEntrada.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblEntrada.Location = new System.Drawing.Point(16, 70);
            this.lblEntrada.Name = "lblEntrada";
            this.lblEntrada.Text = "Llegan";
            this.lblEntrada.TabIndex = 2;
            //
            // numEntrada
            //
            this.numEntrada.Location = new System.Drawing.Point(70, 67);
            this.numEntrada.Maximum = new decimal(new int[] { 10000, 0, 0, 0});
            this.numEntrada.Name = "numEntrada";
            this.numEntrada.Size = new System.Drawing.Size(66, 25);
            this.numEntrada.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.numEntrada.ThousandsSeparator = true;
            this.numEntrada.TabIndex = 3;
            //
            // lblVenceEntrada
            //
            this.lblVenceEntrada.AutoSize = true;
            this.lblVenceEntrada.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblVenceEntrada.Location = new System.Drawing.Point(146, 70);
            this.lblVenceEntrada.Name = "lblVenceEntrada";
            this.lblVenceEntrada.Text = "vencen";
            this.lblVenceEntrada.TabIndex = 4;
            //
            // dtpVenceEntrada
            //
            this.dtpVenceEntrada.CustomFormat = "dd/MM/yyyy";
            this.dtpVenceEntrada.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpVenceEntrada.Location = new System.Drawing.Point(198, 67);
            this.dtpVenceEntrada.Name = "dtpVenceEntrada";
            this.dtpVenceEntrada.ShowCheckBox = true;
            this.dtpVenceEntrada.Size = new System.Drawing.Size(146, 25);
            this.dtpVenceEntrada.TabIndex = 5;
            //
            // btnIngresar
            //
            this.btnIngresar.BackColor = System.Drawing.Color.FromArgb(42, 120, 214);
            this.btnIngresar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnIngresar.FlatAppearance.BorderSize = 0;
            this.btnIngresar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnIngresar.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnIngresar.ForeColor = System.Drawing.Color.White;
            this.btnIngresar.Location = new System.Drawing.Point(198, 102);
            this.btnIngresar.Name = "btnIngresar";
            this.btnIngresar.Size = new System.Drawing.Size(146, 32);
            this.btnIngresar.Text = "Ingresar lote";
            this.btnIngresar.UseVisualStyleBackColor = false;
            this.btnIngresar.Click += new System.EventHandler(this.btnIngresar_Click);
            this.btnIngresar.TabIndex = 6;
            //
            // errorProvider1
            //
            this.errorProvider1.BlinkStyle = System.Windows.Forms.ErrorBlinkStyle.NeverBlink;
            this.errorProvider1.ContainerControl = this;
            //
            // FrmInventario
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(243, 245, 249);
            this.ClientSize = new System.Drawing.Size(1100, 600);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Name = "FrmInventario";
            this.Text = "Inventario";
            this.Load += new System.EventHandler(this.FrmInventario_Load);
            this.Activated += new System.EventHandler(this.FrmInventario_Activated);
            this.Controls.Add(this.pnlEntrada);
            this.Controls.Add(this.pnlLotes);
            this.Controls.Add(this.pnlLista);
            this.Controls.Add(this.tlpResumen);
            this.Controls.Add(this.toolStrip1);
            this.Controls.Add(this.pnlEncabezado);
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numEntrada)).EndInit();
            this.pnlEntrada.ResumeLayout(false);
            this.pnlEntrada.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLotes)).EndInit();
            this.pnlLotes.ResumeLayout(false);
            this.pnlLotes.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvInventario)).EndInit();
            this.pnlLista.ResumeLayout(false);
            this.pnlLista.PerformLayout();
            this.pnlTarjetaAlertas.ResumeLayout(false);
            this.pnlTarjetaAlertas.PerformLayout();
            this.pnlTarjetaValor.ResumeLayout(false);
            this.pnlTarjetaValor.PerformLayout();
            this.pnlTarjetaDisponibles.ResumeLayout(false);
            this.pnlTarjetaDisponibles.PerformLayout();
            this.pnlTarjetaBodega.ResumeLayout(false);
            this.pnlTarjetaBodega.PerformLayout();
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
        private System.Windows.Forms.ToolStripLabel lblMostrar;
        private System.Windows.Forms.ToolStripComboBox cboMostrar;
        private System.Windows.Forms.TableLayoutPanel tlpResumen;
        private System.Windows.Forms.Panel pnlTarjetaBodega;
        private System.Windows.Forms.Panel pnlColorBodega;
        private System.Windows.Forms.Label lblTitBodega;
        private System.Windows.Forms.Label lblValorBodega;
        private System.Windows.Forms.Panel pnlTarjetaDisponibles;
        private System.Windows.Forms.Panel pnlColorDisponibles;
        private System.Windows.Forms.Label lblTitDisponibles;
        private System.Windows.Forms.Label lblValorDisponibles;
        private System.Windows.Forms.Panel pnlTarjetaValor;
        private System.Windows.Forms.Panel pnlColorValor;
        private System.Windows.Forms.Label lblTitValor;
        private System.Windows.Forms.Label lblValorInventario;
        private System.Windows.Forms.Panel pnlTarjetaAlertas;
        private System.Windows.Forms.Panel pnlColorAlertas;
        private System.Windows.Forms.Label lblTitAlertas;
        private System.Windows.Forms.Label lblValorAlertas;
        private System.Windows.Forms.Panel pnlLista;
        private System.Windows.Forms.Label lblSeccionLista;
        private System.Windows.Forms.Label lblConteo;
        private System.Windows.Forms.Label lblBuscar;
        private System.Windows.Forms.TextBox txtBuscar;
        private System.Windows.Forms.DataGridView dgvInventario;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCodigo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colProducto;
        private System.Windows.Forms.DataGridViewTextBoxColumn colZona;
        private System.Windows.Forms.DataGridViewTextBoxColumn colFisico;
        private System.Windows.Forms.DataGridViewTextBoxColumn colApartado;
        private System.Windows.Forms.DataGridViewTextBoxColumn colVencido;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDisponible;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMinimo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colProximo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEstado;
        private System.Windows.Forms.Panel pnlLotes;
        private System.Windows.Forms.Label lblSeccionLotes;
        private System.Windows.Forms.Button btnBajaLote;
        private System.Windows.Forms.DataGridView dgvLotes;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLote;
        private System.Windows.Forms.DataGridViewTextBoxColumn colUnidadesLote;
        private System.Windows.Forms.DataGridViewTextBoxColumn colVenceLote;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEstadoLote;
        private System.Windows.Forms.DataGridViewTextBoxColumn colIngresoLote;
        private System.Windows.Forms.Panel pnlEntrada;
        private System.Windows.Forms.Label lblSeccionEntrada;
        private System.Windows.Forms.Label lblProductoEntrada;
        private System.Windows.Forms.Label lblEntrada;
        private System.Windows.Forms.NumericUpDown numEntrada;
        private System.Windows.Forms.Label lblVenceEntrada;
        private System.Windows.Forms.DateTimePicker dtpVenceEntrada;
        private System.Windows.Forms.Button btnIngresar;
        private System.Windows.Forms.ErrorProvider errorProvider1;
    }
}
