namespace SIGLO360.Presentacion
{
    partial class FrmEstanteria
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.pnlDatos = new System.Windows.Forms.Panel();
            this.lblSeccionDatos = new System.Windows.Forms.Label();
            this.lblCodigo = new System.Windows.Forms.Label();
            this.txtCodigo = new System.Windows.Forms.TextBox();
            this.lblNombre = new System.Windows.Forms.Label();
            this.txtNombre = new System.Windows.Forms.TextBox();
            this.lblZona = new System.Windows.Forms.Label();
            this.cboZona = new System.Windows.Forms.ComboBox();
            this.lblLargo = new System.Windows.Forms.Label();
            this.numLargo = new System.Windows.Forms.NumericUpDown();
            this.lblProfundidad = new System.Windows.Forms.Label();
            this.numProfundidad = new System.Windows.Forms.NumericUpDown();
            this.lblAltoNivel = new System.Windows.Forms.Label();
            this.numAltoNivel = new System.Windows.Forms.NumericUpDown();
            this.lblNiveles = new System.Windows.Forms.Label();
            this.numNiveles = new System.Windows.Forms.NumericUpDown();
            this.lnSeparador = new System.Windows.Forms.Panel();
            this.lblSeccionCapacidad = new System.Windows.Forms.Label();
            this.lblCapacidad = new System.Windows.Forms.Label();
            this.lblFormula = new System.Windows.Forms.Label();
            this.lblOcupacion = new System.Windows.Forms.Label();
            this.pnlLista = new System.Windows.Forms.Panel();
            this.lblSeccionLista = new System.Windows.Forms.Label();
            this.lblConteo = new System.Windows.Forms.Label();
            this.dgvEstanterias = new System.Windows.Forms.DataGridView();
            this.colCodigo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colNombre = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colZonaEst = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMedidas = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colNiveles = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCapacidad = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colOcupacion = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlCalculadora = new System.Windows.Forms.Panel();
            this.lblSeccionCalculadora = new System.Windows.Forms.Label();
            this.lblNotaCalculadora = new System.Windows.Forms.Label();
            this.cboProductoCalc = new System.Windows.Forms.ComboBox();
            this.btnCalcularCaben = new System.Windows.Forms.Button();
            this.lblResultadoCaben = new System.Windows.Forms.Label();
            this.pnlEncabezado = new System.Windows.Forms.Panel();
            this.picIcono = new System.Windows.Forms.PictureBox();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.lblSubtitulo = new System.Windows.Forms.Label();
            this.btnCerrar = new System.Windows.Forms.Button();
            this.toolStrip1 = new System.Windows.Forms.ToolStrip();
            this.btnPrimero = new System.Windows.Forms.ToolStripButton();
            this.btnAnterior = new System.Windows.Forms.ToolStripButton();
            this.lblPosicion = new System.Windows.Forms.ToolStripLabel();
            this.btnSiguiente = new System.Windows.Forms.ToolStripButton();
            this.btnUltimo = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.btnNuevo = new System.Windows.Forms.ToolStripButton();
            this.btnAgregar = new System.Windows.Forms.ToolStripButton();
            this.btnModificar = new System.Windows.Forms.ToolStripButton();
            this.btnEliminar = new System.Windows.Forms.ToolStripButton();
            this.btnGuardar = new System.Windows.Forms.ToolStripButton();
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            this.pnlOcupacionZonas = new System.Windows.Forms.Panel();
            this.lblSeccionOcupacion = new System.Windows.Forms.Label();
            this.lblNotaOcupacion = new System.Windows.Forms.Label();
            this.pnlLeyendaVerde = new System.Windows.Forms.Panel();
            this.lblLeyendaVerde = new System.Windows.Forms.Label();
            this.pnlLeyendaNaranja = new System.Windows.Forms.Panel();
            this.lblLeyendaNaranja = new System.Windows.Forms.Label();
            this.pnlLeyendaRojo = new System.Windows.Forms.Panel();
            this.lblLeyendaRojo = new System.Windows.Forms.Label();
            this.flpBarras = new System.Windows.Forms.FlowLayoutPanel();
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.pnlOcupacionZonas.SuspendLayout();
            this.pnlDatos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numLargo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numProfundidad)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numAltoNivel)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numNiveles)).BeginInit();
            this.lnSeparador.SuspendLayout();
            this.pnlLista.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvEstanterias)).BeginInit();
            this.pnlCalculadora.SuspendLayout();
            this.pnlEncabezado.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picIcono)).BeginInit();
            this.toolStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlOcupacionZonas
            // 
            this.pnlOcupacionZonas.Controls.Add(this.lblSeccionOcupacion);
            this.pnlOcupacionZonas.Controls.Add(this.lblNotaOcupacion);
            this.pnlOcupacionZonas.Controls.Add(this.pnlLeyendaVerde);
            this.pnlOcupacionZonas.Controls.Add(this.lblLeyendaVerde);
            this.pnlOcupacionZonas.Controls.Add(this.pnlLeyendaNaranja);
            this.pnlOcupacionZonas.Controls.Add(this.lblLeyendaNaranja);
            this.pnlOcupacionZonas.Controls.Add(this.pnlLeyendaRojo);
            this.pnlOcupacionZonas.Controls.Add(this.lblLeyendaRojo);
            this.pnlOcupacionZonas.Controls.Add(this.flpBarras);
            this.pnlOcupacionZonas.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right));
            this.pnlOcupacionZonas.BackColor = System.Drawing.Color.White;
            this.pnlOcupacionZonas.Location = new System.Drawing.Point(14, 124);
            this.pnlOcupacionZonas.Name = "pnlOcupacionZonas";
            this.pnlOcupacionZonas.Size = new System.Drawing.Size(1072, 84);
            this.pnlOcupacionZonas.TabIndex = 40;
            // 
            // lblSeccionOcupacion
            // 
            this.lblSeccionOcupacion.AutoSize = true;
            this.lblSeccionOcupacion.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSeccionOcupacion.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lblSeccionOcupacion.Location = new System.Drawing.Point(16, 10);
            this.lblSeccionOcupacion.Name = "lblSeccionOcupacion";
            this.lblSeccionOcupacion.Text = "Ocupación por zona";
            this.lblSeccionOcupacion.TabIndex = 41;
            // 
            // lblNotaOcupacion
            // 
            this.lblNotaOcupacion.AutoSize = true;
            this.lblNotaOcupacion.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNotaOcupacion.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblNotaOcupacion.Location = new System.Drawing.Point(170, 14);
            this.lblNotaOcupacion.Name = "lblNotaOcupacion";
            this.lblNotaOcupacion.Text = "Volumen del stock de los productos frente a la capacidad de las estanterías de cada zona";
            this.lblNotaOcupacion.TabIndex = 42;
            // 
            // pnlLeyendaVerde
            // 
            this.pnlLeyendaVerde.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right));
            this.pnlLeyendaVerde.BackColor = System.Drawing.Color.FromArgb(34, 160, 90);
            this.pnlLeyendaVerde.Location = new System.Drawing.Point(735, 16);
            this.pnlLeyendaVerde.Name = "pnlLeyendaVerde";
            this.pnlLeyendaVerde.Size = new System.Drawing.Size(10, 10);
            this.pnlLeyendaVerde.TabIndex = 43;
            // 
            // lblLeyendaVerde
            // 
            this.lblLeyendaVerde.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right));
            this.lblLeyendaVerde.AutoSize = true;
            this.lblLeyendaVerde.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLeyendaVerde.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblLeyendaVerde.Location = new System.Drawing.Point(749, 13);
            this.lblLeyendaVerde.Name = "lblLeyendaVerde";
            this.lblLeyendaVerde.Text = "Menos del 70 %";
            this.lblLeyendaVerde.TabIndex = 44;
            // 
            // pnlLeyendaNaranja
            // 
            this.pnlLeyendaNaranja.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right));
            this.pnlLeyendaNaranja.BackColor = System.Drawing.Color.FromArgb(234, 150, 30);
            this.pnlLeyendaNaranja.Location = new System.Drawing.Point(855, 16);
            this.pnlLeyendaNaranja.Name = "pnlLeyendaNaranja";
            this.pnlLeyendaNaranja.Size = new System.Drawing.Size(10, 10);
            this.pnlLeyendaNaranja.TabIndex = 45;
            // 
            // lblLeyendaNaranja
            // 
            this.lblLeyendaNaranja.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right));
            this.lblLeyendaNaranja.AutoSize = true;
            this.lblLeyendaNaranja.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLeyendaNaranja.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblLeyendaNaranja.Location = new System.Drawing.Point(869, 13);
            this.lblLeyendaNaranja.Name = "lblLeyendaNaranja";
            this.lblLeyendaNaranja.Text = "Del 70 % al 90 %";
            this.lblLeyendaNaranja.TabIndex = 46;
            // 
            // pnlLeyendaRojo
            // 
            this.pnlLeyendaRojo.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right));
            this.pnlLeyendaRojo.BackColor = System.Drawing.Color.FromArgb(220, 60, 60);
            this.pnlLeyendaRojo.Location = new System.Drawing.Point(975, 16);
            this.pnlLeyendaRojo.Name = "pnlLeyendaRojo";
            this.pnlLeyendaRojo.Size = new System.Drawing.Size(10, 10);
            this.pnlLeyendaRojo.TabIndex = 47;
            // 
            // lblLeyendaRojo
            // 
            this.lblLeyendaRojo.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right));
            this.lblLeyendaRojo.AutoSize = true;
            this.lblLeyendaRojo.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLeyendaRojo.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblLeyendaRojo.Location = new System.Drawing.Point(989, 13);
            this.lblLeyendaRojo.Name = "lblLeyendaRojo";
            this.lblLeyendaRojo.Text = "Más del 90 %";
            this.lblLeyendaRojo.TabIndex = 48;
            // 
            // flpBarras
            // 
            this.flpBarras.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right));
            this.flpBarras.BackColor = System.Drawing.Color.White;
            this.flpBarras.Location = new System.Drawing.Point(16, 38);
            this.flpBarras.Name = "flpBarras";
            this.flpBarras.Size = new System.Drawing.Size(1040, 40);
            this.flpBarras.TabIndex = 49;
            this.flpBarras.WrapContents = false;
            this.flpBarras.Resize += new System.EventHandler(this.flpBarras_Resize);
            // 
            // pnlDatos
            // 
            this.pnlDatos.Controls.Add(this.lblSeccionDatos);
            this.pnlDatos.Controls.Add(this.lblCodigo);
            this.pnlDatos.Controls.Add(this.txtCodigo);
            this.pnlDatos.Controls.Add(this.lblNombre);
            this.pnlDatos.Controls.Add(this.txtNombre);
            this.pnlDatos.Controls.Add(this.lblZona);
            this.pnlDatos.Controls.Add(this.cboZona);
            this.pnlDatos.Controls.Add(this.lblLargo);
            this.pnlDatos.Controls.Add(this.numLargo);
            this.pnlDatos.Controls.Add(this.lblProfundidad);
            this.pnlDatos.Controls.Add(this.numProfundidad);
            this.pnlDatos.Controls.Add(this.lblAltoNivel);
            this.pnlDatos.Controls.Add(this.numAltoNivel);
            this.pnlDatos.Controls.Add(this.lblNiveles);
            this.pnlDatos.Controls.Add(this.numNiveles);
            this.pnlDatos.Controls.Add(this.lnSeparador);
            this.pnlDatos.Controls.Add(this.lblSeccionCapacidad);
            this.pnlDatos.Controls.Add(this.lblCapacidad);
            this.pnlDatos.Controls.Add(this.lblFormula);
            this.pnlDatos.Controls.Add(this.lblOcupacion);
            this.pnlDatos.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left));
            this.pnlDatos.AutoScroll = true;
            this.pnlDatos.BackColor = System.Drawing.Color.White;
            this.pnlDatos.Location = new System.Drawing.Point(14, 220);
            this.pnlDatos.Name = "pnlDatos";
            this.pnlDatos.Size = new System.Drawing.Size(410, 448);
            this.pnlDatos.TabIndex = 0;
            // 
            // lblSeccionDatos
            // 
            this.lblSeccionDatos.AutoSize = true;
            this.lblSeccionDatos.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSeccionDatos.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lblSeccionDatos.Location = new System.Drawing.Point(16, 12);
            this.lblSeccionDatos.Name = "lblSeccionDatos";
            this.lblSeccionDatos.Text = "Datos de la estantería";
            this.lblSeccionDatos.TabIndex = 1;
            // 
            // lblCodigo
            // 
            this.lblCodigo.AutoSize = true;
            this.lblCodigo.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblCodigo.Location = new System.Drawing.Point(16, 45);
            this.lblCodigo.Name = "lblCodigo";
            this.lblCodigo.Text = "Código";
            this.lblCodigo.TabIndex = 2;
            // 
            // txtCodigo
            // 
            this.txtCodigo.Location = new System.Drawing.Point(150, 42);
            this.txtCodigo.MaxLength = 10;
            this.txtCodigo.Name = "txtCodigo";
            this.txtCodigo.Size = new System.Drawing.Size(100, 25);
            this.txtCodigo.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.txtCodigo.ReadOnly = true;
            this.txtCodigo.TabStop = false;
            this.txtCodigo.TabIndex = 3;
            // 
            // lblNombre
            // 
            this.lblNombre.AutoSize = true;
            this.lblNombre.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblNombre.Location = new System.Drawing.Point(16, 77);
            this.lblNombre.Name = "lblNombre";
            this.lblNombre.Text = "Nombre";
            this.lblNombre.TabIndex = 4;
            // 
            // txtNombre
            // 
            this.txtNombre.Location = new System.Drawing.Point(150, 74);
            this.txtNombre.MaxLength = 60;
            this.txtNombre.Name = "txtNombre";
            this.txtNombre.Size = new System.Drawing.Size(240, 25);
            this.txtNombre.TabIndex = 5;
            // 
            // lblZona
            // 
            this.lblZona.AutoSize = true;
            this.lblZona.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblZona.Location = new System.Drawing.Point(16, 109);
            this.lblZona.Name = "lblZona";
            this.lblZona.Text = "Zona";
            this.lblZona.TabIndex = 6;
            // 
            // cboZona
            // 
            this.cboZona.FormattingEnabled = true;
            this.cboZona.Location = new System.Drawing.Point(150, 106);
            this.cboZona.Name = "cboZona";
            this.cboZona.Size = new System.Drawing.Size(240, 25);
            this.cboZona.TabIndex = 7;
            // 
            // lblLargo
            // 
            this.lblLargo.AutoSize = true;
            this.lblLargo.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblLargo.Location = new System.Drawing.Point(16, 141);
            this.lblLargo.Name = "lblLargo";
            this.lblLargo.Text = "Largo (cm)";
            this.lblLargo.TabIndex = 8;
            // 
            // numLargo
            // 
            this.numLargo.DecimalPlaces = 1;
            this.numLargo.Location = new System.Drawing.Point(150, 138);
            this.numLargo.Maximum = new decimal(new int[] { 1000, 0, 0, 0});
            this.numLargo.Name = "numLargo";
            this.numLargo.Size = new System.Drawing.Size(90, 25);
            this.numLargo.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.numLargo.ThousandsSeparator = true;
            this.numLargo.ValueChanged += new System.EventHandler(this.Medidas_ValueChanged);
            this.numLargo.TabIndex = 9;
            // 
            // lblProfundidad
            // 
            this.lblProfundidad.AutoSize = true;
            this.lblProfundidad.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblProfundidad.Location = new System.Drawing.Point(16, 173);
            this.lblProfundidad.Name = "lblProfundidad";
            this.lblProfundidad.Text = "Profundidad (cm)";
            this.lblProfundidad.TabIndex = 10;
            // 
            // numProfundidad
            // 
            this.numProfundidad.DecimalPlaces = 1;
            this.numProfundidad.Location = new System.Drawing.Point(150, 170);
            this.numProfundidad.Maximum = new decimal(new int[] { 1000, 0, 0, 0});
            this.numProfundidad.Name = "numProfundidad";
            this.numProfundidad.Size = new System.Drawing.Size(90, 25);
            this.numProfundidad.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.numProfundidad.ThousandsSeparator = true;
            this.numProfundidad.ValueChanged += new System.EventHandler(this.Medidas_ValueChanged);
            this.numProfundidad.TabIndex = 11;
            // 
            // lblAltoNivel
            // 
            this.lblAltoNivel.AutoSize = true;
            this.lblAltoNivel.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblAltoNivel.Location = new System.Drawing.Point(16, 205);
            this.lblAltoNivel.Name = "lblAltoNivel";
            this.lblAltoNivel.Text = "Alto de nivel (cm)";
            this.lblAltoNivel.TabIndex = 12;
            // 
            // numAltoNivel
            // 
            this.numAltoNivel.DecimalPlaces = 1;
            this.numAltoNivel.Location = new System.Drawing.Point(150, 202);
            this.numAltoNivel.Maximum = new decimal(new int[] { 1000, 0, 0, 0});
            this.numAltoNivel.Name = "numAltoNivel";
            this.numAltoNivel.Size = new System.Drawing.Size(90, 25);
            this.numAltoNivel.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.numAltoNivel.ThousandsSeparator = true;
            this.numAltoNivel.ValueChanged += new System.EventHandler(this.Medidas_ValueChanged);
            this.numAltoNivel.TabIndex = 13;
            // 
            // lblNiveles
            // 
            this.lblNiveles.AutoSize = true;
            this.lblNiveles.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblNiveles.Location = new System.Drawing.Point(16, 237);
            this.lblNiveles.Name = "lblNiveles";
            this.lblNiveles.Text = "Niveles";
            this.lblNiveles.TabIndex = 14;
            // 
            // numNiveles
            // 
            this.numNiveles.Location = new System.Drawing.Point(150, 234);
            this.numNiveles.Maximum = new decimal(new int[] { 20, 0, 0, 0});
            this.numNiveles.Minimum = new decimal(new int[] { 1, 0, 0, 0});
            this.numNiveles.Name = "numNiveles";
            this.numNiveles.Size = new System.Drawing.Size(90, 25);
            this.numNiveles.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.numNiveles.ThousandsSeparator = true;
            this.numNiveles.Value = new decimal(new int[] { 1, 0, 0, 0});
            this.numNiveles.ValueChanged += new System.EventHandler(this.Medidas_ValueChanged);
            this.numNiveles.TabIndex = 15;
            // 
            // lnSeparador
            // 
            this.lnSeparador.BackColor = System.Drawing.Color.FromArgb(225, 230, 238);
            this.lnSeparador.Location = new System.Drawing.Point(16, 276);
            this.lnSeparador.Name = "lnSeparador";
            this.lnSeparador.Size = new System.Drawing.Size(378, 1);
            this.lnSeparador.TabIndex = 16;
            // 
            // lblSeccionCapacidad
            // 
            this.lblSeccionCapacidad.AutoSize = true;
            this.lblSeccionCapacidad.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSeccionCapacidad.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lblSeccionCapacidad.Location = new System.Drawing.Point(16, 286);
            this.lblSeccionCapacidad.Name = "lblSeccionCapacidad";
            this.lblSeccionCapacidad.Text = "Capacidad";
            this.lblSeccionCapacidad.TabIndex = 17;
            // 
            // lblCapacidad
            // 
            this.lblCapacidad.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCapacidad.ForeColor = System.Drawing.Color.FromArgb(42, 120, 214);
            this.lblCapacidad.Location = new System.Drawing.Point(16, 314);
            this.lblCapacidad.Name = "lblCapacidad";
            this.lblCapacidad.Size = new System.Drawing.Size(378, 30);
            this.lblCapacidad.Text = "0 L";
            this.lblCapacidad.TabIndex = 18;
            // 
            // lblFormula
            // 
            this.lblFormula.AutoSize = true;
            this.lblFormula.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFormula.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblFormula.Location = new System.Drawing.Point(18, 348);
            this.lblFormula.Name = "lblFormula";
            this.lblFormula.Text = "V = largo × profundidad × alto de nivel × niveles";
            this.lblFormula.TabIndex = 19;
            // 
            // lblOcupacion
            // 
            this.lblOcupacion.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblOcupacion.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblOcupacion.Location = new System.Drawing.Point(16, 372);
            this.lblOcupacion.Name = "lblOcupacion";
            this.lblOcupacion.Size = new System.Drawing.Size(378, 48);
            this.lblOcupacion.Text = "";
            this.lblOcupacion.TabIndex = 20;
            // 
            // pnlLista
            // 
            this.pnlLista.Controls.Add(this.lblSeccionLista);
            this.pnlLista.Controls.Add(this.lblConteo);
            this.pnlLista.Controls.Add(this.dgvEstanterias);
            this.pnlLista.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right));
            this.pnlLista.BackColor = System.Drawing.Color.White;
            this.pnlLista.Location = new System.Drawing.Point(436, 220);
            this.pnlLista.Name = "pnlLista";
            this.pnlLista.Size = new System.Drawing.Size(650, 236);
            this.pnlLista.TabIndex = 21;
            // 
            // lblSeccionLista
            // 
            this.lblSeccionLista.AutoSize = true;
            this.lblSeccionLista.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSeccionLista.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lblSeccionLista.Location = new System.Drawing.Point(16, 12);
            this.lblSeccionLista.Name = "lblSeccionLista";
            this.lblSeccionLista.Text = "Estanterías de la tienda";
            this.lblSeccionLista.TabIndex = 22;
            // 
            // lblConteo
            // 
            this.lblConteo.AutoSize = true;
            this.lblConteo.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblConteo.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblConteo.Location = new System.Drawing.Point(190, 16);
            this.lblConteo.Name = "lblConteo";
            this.lblConteo.Text = "0 estanterías";
            this.lblConteo.TabIndex = 23;
            // 
            // dgvEstanterias
            // 
            this.dgvEstanterias.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colCodigo,
            this.colNombre,
            this.colZonaEst,
            this.colMedidas,
            this.colNiveles,
            this.colCapacidad,
            this.colOcupacion});
            this.dgvEstanterias.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right));
            this.dgvEstanterias.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvEstanterias.Location = new System.Drawing.Point(16, 44);
            this.dgvEstanterias.Name = "dgvEstanterias";
            this.dgvEstanterias.Size = new System.Drawing.Size(618, 176);
            this.dgvEstanterias.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvEstanterias_CellClick);
            this.dgvEstanterias.TabIndex = 24;
            // 
            // colCodigo
            // 
            this.colCodigo.FillWeight = 50F;
            this.colCodigo.HeaderText = "Código";
            this.colCodigo.Name = "colCodigo";
            this.colCodigo.ReadOnly = true;
            // 
            // colNombre
            // 
            this.colNombre.FillWeight = 140F;
            this.colNombre.HeaderText = "Nombre";
            this.colNombre.Name = "colNombre";
            this.colNombre.ReadOnly = true;
            // 
            // colZonaEst
            // 
            this.colZonaEst.FillWeight = 90F;
            this.colZonaEst.HeaderText = "Zona";
            this.colZonaEst.Name = "colZonaEst";
            this.colZonaEst.ReadOnly = true;
            // 
            // colMedidas
            // 
            this.colMedidas.FillWeight = 100F;
            this.colMedidas.HeaderText = "Medidas (cm)";
            this.colMedidas.Name = "colMedidas";
            this.colMedidas.ReadOnly = true;
            // 
            // colNiveles
            // 
            this.colNiveles.FillWeight = 55F;
            this.colNiveles.HeaderText = "Niveles";
            this.colNiveles.Name = "colNiveles";
            this.colNiveles.ReadOnly = true;
            // 
            // colCapacidad
            // 
            this.colCapacidad.FillWeight = 80F;
            this.colCapacidad.HeaderText = "Capacidad";
            this.colCapacidad.Name = "colCapacidad";
            this.colCapacidad.ReadOnly = true;
            // 
            // colOcupacion
            // 
            this.colOcupacion.FillWeight = 90F;
            this.colOcupacion.HeaderText = "Ocupación zona";
            this.colOcupacion.Name = "colOcupacion";
            this.colOcupacion.ReadOnly = true;
            // 
            // pnlCalculadora
            // 
            this.pnlCalculadora.Controls.Add(this.lblSeccionCalculadora);
            this.pnlCalculadora.Controls.Add(this.lblNotaCalculadora);
            this.pnlCalculadora.Controls.Add(this.cboProductoCalc);
            this.pnlCalculadora.Controls.Add(this.btnCalcularCaben);
            this.pnlCalculadora.Controls.Add(this.lblResultadoCaben);
            this.pnlCalculadora.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right));
            this.pnlCalculadora.BackColor = System.Drawing.Color.White;
            this.pnlCalculadora.Location = new System.Drawing.Point(436, 468);
            this.pnlCalculadora.Name = "pnlCalculadora";
            this.pnlCalculadora.Size = new System.Drawing.Size(650, 200);
            this.pnlCalculadora.TabIndex = 25;
            // 
            // lblSeccionCalculadora
            // 
            this.lblSeccionCalculadora.AutoSize = true;
            this.lblSeccionCalculadora.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSeccionCalculadora.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lblSeccionCalculadora.Location = new System.Drawing.Point(14, 10);
            this.lblSeccionCalculadora.Name = "lblSeccionCalculadora";
            this.lblSeccionCalculadora.Text = "¿Cuántas unidades caben?";
            this.lblSeccionCalculadora.TabIndex = 26;
            // 
            // lblNotaCalculadora
            // 
            this.lblNotaCalculadora.AutoSize = true;
            this.lblNotaCalculadora.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNotaCalculadora.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblNotaCalculadora.Location = new System.Drawing.Point(16, 34);
            this.lblNotaCalculadora.Name = "lblNotaCalculadora";
            this.lblNotaCalculadora.Text = "En la estantería seleccionada";
            this.lblNotaCalculadora.TabIndex = 27;
            // 
            // cboProductoCalc
            // 
            this.cboProductoCalc.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboProductoCalc.FormattingEnabled = true;
            this.cboProductoCalc.Location = new System.Drawing.Point(16, 58);
            this.cboProductoCalc.Name = "cboProductoCalc";
            this.cboProductoCalc.Size = new System.Drawing.Size(400, 25);
            this.cboProductoCalc.TabIndex = 28;
            // 
            // btnCalcularCaben
            // 
            this.btnCalcularCaben.BackColor = System.Drawing.Color.White;
            this.btnCalcularCaben.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCalcularCaben.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCalcularCaben.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCalcularCaben.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.btnCalcularCaben.Image = global::SIGLO360.Properties.Resources.calcular;
            this.btnCalcularCaben.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnCalcularCaben.Location = new System.Drawing.Point(428, 54);
            this.btnCalcularCaben.Name = "btnCalcularCaben";
            this.btnCalcularCaben.Size = new System.Drawing.Size(120, 32);
            this.btnCalcularCaben.Text = "Calcular";
            this.btnCalcularCaben.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnCalcularCaben.UseVisualStyleBackColor = false;
            this.btnCalcularCaben.Click += new System.EventHandler(this.btnCalcularCaben_Click);
            this.btnCalcularCaben.TabIndex = 29;
            // 
            // lblResultadoCaben
            // 
            this.lblResultadoCaben.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblResultadoCaben.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lblResultadoCaben.Location = new System.Drawing.Point(16, 100);
            this.lblResultadoCaben.Name = "lblResultadoCaben";
            this.lblResultadoCaben.Size = new System.Drawing.Size(618, 80);
            this.lblResultadoCaben.Text = "";
            this.lblResultadoCaben.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right));
            this.lblResultadoCaben.TabIndex = 30;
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
            this.pnlEncabezado.TabIndex = 31;
            // 
            // picIcono
            // 
            this.picIcono.Image = global::SIGLO360.Properties.Resources.estanterias32;
            this.picIcono.Location = new System.Drawing.Point(18, 12);
            this.picIcono.Name = "picIcono";
            this.picIcono.Size = new System.Drawing.Size(32, 32);
            this.picIcono.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.picIcono.TabStop = false;
            this.picIcono.TabIndex = 32;
            // 
            // lblTitulo
            // 
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitulo.ForeColor = System.Drawing.Color.White;
            this.lblTitulo.Location = new System.Drawing.Point(58, 4);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Text = "Estanterías";
            this.lblTitulo.TabIndex = 33;
            // 
            // lblSubtitulo
            // 
            this.lblSubtitulo.AutoSize = true;
            this.lblSubtitulo.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSubtitulo.ForeColor = System.Drawing.Color.FromArgb(169, 180, 207);
            this.lblSubtitulo.Location = new System.Drawing.Point(60, 32);
            this.lblSubtitulo.Name = "lblSubtitulo";
            this.lblSubtitulo.Text = "Espacio disponible por zona y cálculo de capacidad";
            this.lblSubtitulo.TabIndex = 34;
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
            this.btnCerrar.TabIndex = 35;
            // 
            // toolStrip1
            // 
            this.toolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.btnPrimero,
            this.btnAnterior,
            this.lblPosicion,
            this.btnSiguiente,
            this.btnUltimo,
            this.toolStripSeparator1,
            this.btnNuevo,
            this.btnAgregar,
            this.btnModificar,
            this.btnEliminar,
            this.btnGuardar});
            this.toolStrip1.BackColor = System.Drawing.Color.White;
            this.toolStrip1.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.toolStrip1.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.toolStrip1.Location = new System.Drawing.Point(0, 0);
            this.toolStrip1.Name = "toolStrip1";
            this.toolStrip1.Padding = new System.Windows.Forms.Padding(8, 2, 8, 2);
            this.toolStrip1.Size = new System.Drawing.Size(1100, 56);
            this.toolStrip1.Text = "toolStrip1";
            this.toolStrip1.TabIndex = 36;
            // 
            // btnPrimero
            // 
            this.btnPrimero.Image = global::SIGLO360.Properties.Resources.primero;
            this.btnPrimero.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btnPrimero.Name = "btnPrimero";
            this.btnPrimero.Size = new System.Drawing.Size(64, 49);
            this.btnPrimero.Text = "Primero";
            this.btnPrimero.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.btnPrimero.ToolTipText = "Ir al primer registro";
            this.btnPrimero.Click += new System.EventHandler(this.btnPrimero_Click);
            // 
            // btnAnterior
            // 
            this.btnAnterior.Image = global::SIGLO360.Properties.Resources.anterior;
            this.btnAnterior.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btnAnterior.Name = "btnAnterior";
            this.btnAnterior.Size = new System.Drawing.Size(64, 49);
            this.btnAnterior.Text = "Anterior";
            this.btnAnterior.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.btnAnterior.ToolTipText = "Registro anterior";
            this.btnAnterior.Click += new System.EventHandler(this.btnAnterior_Click);
            // 
            // lblPosicion
            // 
            this.lblPosicion.AutoSize = false;
            this.lblPosicion.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPosicion.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lblPosicion.Name = "lblPosicion";
            this.lblPosicion.Size = new System.Drawing.Size(70, 52);
            this.lblPosicion.Text = "0 / 0";
            // 
            // btnSiguiente
            // 
            this.btnSiguiente.Image = global::SIGLO360.Properties.Resources.siguiente;
            this.btnSiguiente.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btnSiguiente.Name = "btnSiguiente";
            this.btnSiguiente.Size = new System.Drawing.Size(64, 49);
            this.btnSiguiente.Text = "Siguiente";
            this.btnSiguiente.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.btnSiguiente.ToolTipText = "Registro siguiente";
            this.btnSiguiente.Click += new System.EventHandler(this.btnSiguiente_Click);
            // 
            // btnUltimo
            // 
            this.btnUltimo.Image = global::SIGLO360.Properties.Resources.ultimo;
            this.btnUltimo.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btnUltimo.Name = "btnUltimo";
            this.btnUltimo.Size = new System.Drawing.Size(64, 49);
            this.btnUltimo.Text = "Último";
            this.btnUltimo.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.btnUltimo.ToolTipText = "Ir al último registro";
            this.btnUltimo.Click += new System.EventHandler(this.btnUltimo_Click);
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(6, 52);
            // 
            // btnNuevo
            // 
            this.btnNuevo.Image = global::SIGLO360.Properties.Resources.nuevo;
            this.btnNuevo.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btnNuevo.Name = "btnNuevo";
            this.btnNuevo.Size = new System.Drawing.Size(64, 49);
            this.btnNuevo.Text = "Nuevo";
            this.btnNuevo.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.btnNuevo.ToolTipText = "Limpiar el formulario para un registro nuevo";
            this.btnNuevo.Click += new System.EventHandler(this.btnNuevo_Click);
            // 
            // btnAgregar
            // 
            this.btnAgregar.Enabled = false;
            this.btnAgregar.Image = global::SIGLO360.Properties.Resources.agregar;
            this.btnAgregar.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btnAgregar.Name = "btnAgregar";
            this.btnAgregar.Size = new System.Drawing.Size(64, 49);
            this.btnAgregar.Text = "Agregar";
            this.btnAgregar.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.btnAgregar.ToolTipText = "Agregar el registro nuevo a la lista";
            this.btnAgregar.Click += new System.EventHandler(this.btnAgregar_Click);
            // 
            // btnModificar
            // 
            this.btnModificar.Image = global::SIGLO360.Properties.Resources.modificar;
            this.btnModificar.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btnModificar.Name = "btnModificar";
            this.btnModificar.Size = new System.Drawing.Size(64, 49);
            this.btnModificar.Text = "Modificar";
            this.btnModificar.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.btnModificar.ToolTipText = "Guardar en la lista los cambios del registro actual";
            this.btnModificar.Click += new System.EventHandler(this.btnModificar_Click);
            // 
            // btnEliminar
            // 
            this.btnEliminar.Image = global::SIGLO360.Properties.Resources.eliminar;
            this.btnEliminar.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btnEliminar.Name = "btnEliminar";
            this.btnEliminar.Size = new System.Drawing.Size(64, 49);
            this.btnEliminar.Text = "Eliminar";
            this.btnEliminar.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.btnEliminar.ToolTipText = "Eliminar el registro actual";
            this.btnEliminar.Click += new System.EventHandler(this.btnEliminar_Click);
            // 
            // btnGuardar
            // 
            this.btnGuardar.Enabled = false;
            this.btnGuardar.Image = global::SIGLO360.Properties.Resources.guardar;
            this.btnGuardar.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btnGuardar.Name = "btnGuardar";
            this.btnGuardar.Size = new System.Drawing.Size(64, 49);
            this.btnGuardar.Text = "Guardar";
            this.btnGuardar.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.btnGuardar.ToolTipText = "Guardar los cambios en el archivo";
            this.btnGuardar.Click += new System.EventHandler(this.btnGuardar_Click);
            // 
            // errorProvider1
            // 
            this.errorProvider1.BlinkStyle = System.Windows.Forms.ErrorBlinkStyle.NeverBlink;
            this.errorProvider1.ContainerControl = this;
            // 
            // FrmEstanteria
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(243, 245, 249);
            this.ClientSize = new System.Drawing.Size(1100, 680);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Name = "FrmEstanteria";
            this.Text = "Estanterías";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.FrmEstanteria_FormClosing);
            this.Load += new System.EventHandler(this.FrmEstanteria_Load);
            this.Controls.Add(this.pnlOcupacionZonas);
            this.Controls.Add(this.pnlDatos);
            this.Controls.Add(this.pnlLista);
            this.Controls.Add(this.pnlCalculadora);
            this.Controls.Add(this.pnlEncabezado);
            this.Controls.Add(this.toolStrip1);
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.toolStrip1.ResumeLayout(false);
            this.toolStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picIcono)).EndInit();
            this.pnlEncabezado.ResumeLayout(false);
            this.pnlEncabezado.PerformLayout();
            this.pnlCalculadora.ResumeLayout(false);
            this.pnlCalculadora.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvEstanterias)).EndInit();
            this.pnlLista.ResumeLayout(false);
            this.pnlLista.PerformLayout();
            this.lnSeparador.ResumeLayout(false);
            this.lnSeparador.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numNiveles)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numAltoNivel)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numProfundidad)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numLargo)).EndInit();
            this.pnlDatos.ResumeLayout(false);
            this.pnlOcupacionZonas.ResumeLayout(false);
            this.pnlOcupacionZonas.PerformLayout();
            this.pnlDatos.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }


        private System.Windows.Forms.Panel pnlOcupacionZonas;
        private System.Windows.Forms.Label lblSeccionOcupacion;
        private System.Windows.Forms.Label lblNotaOcupacion;
        private System.Windows.Forms.Panel pnlLeyendaVerde;
        private System.Windows.Forms.Label lblLeyendaVerde;
        private System.Windows.Forms.Panel pnlLeyendaNaranja;
        private System.Windows.Forms.Label lblLeyendaNaranja;
        private System.Windows.Forms.Panel pnlLeyendaRojo;
        private System.Windows.Forms.Label lblLeyendaRojo;
        private System.Windows.Forms.FlowLayoutPanel flpBarras;
        private System.Windows.Forms.ToolTip toolTip1;
        private System.Windows.Forms.Panel pnlDatos;
        private System.Windows.Forms.Label lblSeccionDatos;
        private System.Windows.Forms.Label lblCodigo;
        private System.Windows.Forms.TextBox txtCodigo;
        private System.Windows.Forms.Label lblNombre;
        private System.Windows.Forms.TextBox txtNombre;
        private System.Windows.Forms.Label lblZona;
        private System.Windows.Forms.ComboBox cboZona;
        private System.Windows.Forms.Label lblLargo;
        private System.Windows.Forms.NumericUpDown numLargo;
        private System.Windows.Forms.Label lblProfundidad;
        private System.Windows.Forms.NumericUpDown numProfundidad;
        private System.Windows.Forms.Label lblAltoNivel;
        private System.Windows.Forms.NumericUpDown numAltoNivel;
        private System.Windows.Forms.Label lblNiveles;
        private System.Windows.Forms.NumericUpDown numNiveles;
        private System.Windows.Forms.Panel lnSeparador;
        private System.Windows.Forms.Label lblSeccionCapacidad;
        private System.Windows.Forms.Label lblCapacidad;
        private System.Windows.Forms.Label lblFormula;
        private System.Windows.Forms.Label lblOcupacion;
        private System.Windows.Forms.Panel pnlLista;
        private System.Windows.Forms.Label lblSeccionLista;
        private System.Windows.Forms.Label lblConteo;
        private System.Windows.Forms.DataGridView dgvEstanterias;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCodigo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNombre;
        private System.Windows.Forms.DataGridViewTextBoxColumn colZonaEst;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMedidas;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNiveles;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCapacidad;
        private System.Windows.Forms.DataGridViewTextBoxColumn colOcupacion;
        private System.Windows.Forms.Panel pnlCalculadora;
        private System.Windows.Forms.Label lblSeccionCalculadora;
        private System.Windows.Forms.Label lblNotaCalculadora;
        private System.Windows.Forms.ComboBox cboProductoCalc;
        private System.Windows.Forms.Button btnCalcularCaben;
        private System.Windows.Forms.Label lblResultadoCaben;
        private System.Windows.Forms.Panel pnlEncabezado;
        private System.Windows.Forms.PictureBox picIcono;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblSubtitulo;
        private System.Windows.Forms.Button btnCerrar;
        private System.Windows.Forms.ToolStrip toolStrip1;
        private System.Windows.Forms.ToolStripButton btnPrimero;
        private System.Windows.Forms.ToolStripButton btnAnterior;
        private System.Windows.Forms.ToolStripLabel lblPosicion;
        private System.Windows.Forms.ToolStripButton btnSiguiente;
        private System.Windows.Forms.ToolStripButton btnUltimo;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripButton btnNuevo;
        private System.Windows.Forms.ToolStripButton btnAgregar;
        private System.Windows.Forms.ToolStripButton btnModificar;
        private System.Windows.Forms.ToolStripButton btnEliminar;
        private System.Windows.Forms.ToolStripButton btnGuardar;
        private System.Windows.Forms.ErrorProvider errorProvider1;
    }
}
