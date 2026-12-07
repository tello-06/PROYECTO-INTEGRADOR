namespace SIGLO360.Presentacion
{
    partial class FrmDespacho
    {
        /// Variable del diseñador necesaria.
        private System.ComponentModel.IContainer components = null;


        /// Limpiar los recursos que se estén usando.
        ///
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

        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.pnlModalidad = new System.Windows.Forms.Panel();
            this.lblSeccionModalidad = new System.Windows.Forms.Label();
            this.rdbTienda = new System.Windows.Forms.RadioButton();
            this.rdbDomicilio = new System.Windows.Forms.RadioButton();
            this.lblElija = new System.Windows.Forms.Label();
            this.pnlTienda = new System.Windows.Forms.Panel();
            this.lblSeccionTienda = new System.Windows.Forms.Label();
            this.lblInfoTienda = new System.Windows.Forms.Label();
            this.pnlDomicilio = new System.Windows.Forms.Panel();
            this.lblSeccionDomicilio = new System.Windows.Forms.Label();
            this.lblFormula = new System.Windows.Forms.Label();
            this.lblClienteDom = new System.Windows.Forms.Label();
            this.lblDireccionDom = new System.Windows.Forms.Label();
            this.lblBarrioDom = new System.Windows.Forms.Label();
            this.lblDistancia = new System.Windows.Forms.Label();
            this.txtDistancia = new System.Windows.Forms.TextBox();
            this.lblNotaDistancia = new System.Windows.Forms.Label();
            this.lnSeparador = new System.Windows.Forms.Panel();
            this.lblTitPeso = new System.Windows.Forms.Label();
            this.lblPeso = new System.Windows.Forms.Label();
            this.lblTitCosto = new System.Windows.Forms.Label();
            this.lblCostoDomicilio = new System.Windows.Forms.Label();
            this.lblTitPorKm = new System.Windows.Forms.Label();
            this.lblPorKm = new System.Windows.Forms.Label();
            this.lblTitPorKg = new System.Windows.Forms.Label();
            this.lblPorKg = new System.Windows.Forms.Label();
            this.btnDespachar = new System.Windows.Forms.Button();
            this.btnCancelar = new System.Windows.Forms.Button();
            this.pnlEncabezado = new System.Windows.Forms.Panel();
            this.picIcono = new System.Windows.Forms.PictureBox();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.lblSubtitulo = new System.Windows.Forms.Label();
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            this.pnlModalidad.SuspendLayout();
            this.pnlTienda.SuspendLayout();
            this.pnlDomicilio.SuspendLayout();
            this.lnSeparador.SuspendLayout();
            this.pnlEncabezado.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picIcono)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlModalidad
            // 
            this.pnlModalidad.Controls.Add(this.lblSeccionModalidad);
            this.pnlModalidad.Controls.Add(this.rdbTienda);
            this.pnlModalidad.Controls.Add(this.rdbDomicilio);
            this.pnlModalidad.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left));
            this.pnlModalidad.BackColor = System.Drawing.Color.White;
            this.pnlModalidad.Location = new System.Drawing.Point(14, 70);
            this.pnlModalidad.Name = "pnlModalidad";
            this.pnlModalidad.Size = new System.Drawing.Size(592, 84);
            this.pnlModalidad.TabIndex = 0;
            // 
            // lblSeccionModalidad
            // 
            this.lblSeccionModalidad.AutoSize = true;
            this.lblSeccionModalidad.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSeccionModalidad.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lblSeccionModalidad.Location = new System.Drawing.Point(16, 12);
            this.lblSeccionModalidad.Name = "lblSeccionModalidad";
            this.lblSeccionModalidad.Text = "¿Cómo se entrega el pedido?";
            this.lblSeccionModalidad.TabIndex = 1;
            // 
            // rdbTienda
            // 
            this.rdbTienda.AutoSize = true;
            this.rdbTienda.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rdbTienda.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.rdbTienda.Location = new System.Drawing.Point(16, 46);
            this.rdbTienda.Name = "rdbTienda";
            this.rdbTienda.Text = "En tienda (el cliente lo recoge)";
            this.rdbTienda.UseVisualStyleBackColor = true;
            this.rdbTienda.CheckedChanged += new System.EventHandler(this.Modalidad_CheckedChanged);
            this.rdbTienda.TabIndex = 2;
            // 
            // rdbDomicilio
            // 
            this.rdbDomicilio.AutoSize = true;
            this.rdbDomicilio.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rdbDomicilio.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.rdbDomicilio.Location = new System.Drawing.Point(320, 46);
            this.rdbDomicilio.Name = "rdbDomicilio";
            this.rdbDomicilio.Text = "A domicilio";
            this.rdbDomicilio.UseVisualStyleBackColor = true;
            this.rdbDomicilio.CheckedChanged += new System.EventHandler(this.Modalidad_CheckedChanged);
            this.rdbDomicilio.TabIndex = 3;
            // 
            // lblElija
            // 
            this.lblElija.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblElija.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblElija.Location = new System.Drawing.Point(14, 170);
            this.lblElija.Name = "lblElija";
            this.lblElija.Size = new System.Drawing.Size(592, 24);
            this.lblElija.Text = "Seleccione la modalidad de entrega para continuar.";
            this.lblElija.TabIndex = 4;
            // 
            // pnlTienda
            // 
            this.pnlTienda.Controls.Add(this.lblSeccionTienda);
            this.pnlTienda.Controls.Add(this.lblInfoTienda);
            this.pnlTienda.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left));
            this.pnlTienda.BackColor = System.Drawing.Color.White;
            this.pnlTienda.Location = new System.Drawing.Point(14, 166);
            this.pnlTienda.Name = "pnlTienda";
            this.pnlTienda.Size = new System.Drawing.Size(592, 240);
            this.pnlTienda.TabIndex = 5;
            // 
            // lblSeccionTienda
            // 
            this.lblSeccionTienda.AutoSize = true;
            this.lblSeccionTienda.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSeccionTienda.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lblSeccionTienda.Location = new System.Drawing.Point(16, 12);
            this.lblSeccionTienda.Name = "lblSeccionTienda";
            this.lblSeccionTienda.Text = "Recogida en tienda";
            this.lblSeccionTienda.TabIndex = 6;
            // 
            // lblInfoTienda
            // 
            this.lblInfoTienda.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblInfoTienda.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblInfoTienda.Location = new System.Drawing.Point(16, 44);
            this.lblInfoTienda.Name = "lblInfoTienda";
            this.lblInfoTienda.Size = new System.Drawing.Size(560, 180);
            this.lblInfoTienda.Text = "";
            this.lblInfoTienda.TabIndex = 7;
            // 
            // pnlDomicilio
            // 
            this.pnlDomicilio.Controls.Add(this.lblSeccionDomicilio);
            this.pnlDomicilio.Controls.Add(this.lblFormula);
            this.pnlDomicilio.Controls.Add(this.lblClienteDom);
            this.pnlDomicilio.Controls.Add(this.lblDireccionDom);
            this.pnlDomicilio.Controls.Add(this.lblBarrioDom);
            this.pnlDomicilio.Controls.Add(this.lblDistancia);
            this.pnlDomicilio.Controls.Add(this.txtDistancia);
            this.pnlDomicilio.Controls.Add(this.lblNotaDistancia);
            this.pnlDomicilio.Controls.Add(this.lnSeparador);
            this.pnlDomicilio.Controls.Add(this.lblTitPeso);
            this.pnlDomicilio.Controls.Add(this.lblPeso);
            this.pnlDomicilio.Controls.Add(this.lblTitCosto);
            this.pnlDomicilio.Controls.Add(this.lblCostoDomicilio);
            this.pnlDomicilio.Controls.Add(this.lblTitPorKm);
            this.pnlDomicilio.Controls.Add(this.lblPorKm);
            this.pnlDomicilio.Controls.Add(this.lblTitPorKg);
            this.pnlDomicilio.Controls.Add(this.lblPorKg);
            this.pnlDomicilio.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left));
            this.pnlDomicilio.BackColor = System.Drawing.Color.White;
            this.pnlDomicilio.Location = new System.Drawing.Point(14, 166);
            this.pnlDomicilio.Name = "pnlDomicilio";
            this.pnlDomicilio.Size = new System.Drawing.Size(592, 240);
            this.pnlDomicilio.TabIndex = 8;
            // 
            // lblSeccionDomicilio
            // 
            this.lblSeccionDomicilio.AutoSize = true;
            this.lblSeccionDomicilio.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSeccionDomicilio.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lblSeccionDomicilio.Location = new System.Drawing.Point(16, 12);
            this.lblSeccionDomicilio.Name = "lblSeccionDomicilio";
            this.lblSeccionDomicilio.Text = "Entrega a domicilio";
            this.lblSeccionDomicilio.TabIndex = 9;
            // 
            // lblFormula
            // 
            this.lblFormula.AutoSize = true;
            this.lblFormula.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFormula.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblFormula.Location = new System.Drawing.Point(180, 16);
            this.lblFormula.Name = "lblFormula";
            this.lblFormula.Text = "C(d,w) = c0 + c1·d + c2·d·w";
            this.lblFormula.TabIndex = 10;
            // 
            // lblClienteDom
            // 
            this.lblClienteDom.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblClienteDom.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblClienteDom.Location = new System.Drawing.Point(16, 42);
            this.lblClienteDom.Name = "lblClienteDom";
            this.lblClienteDom.Size = new System.Drawing.Size(560, 20);
            this.lblClienteDom.Text = "";
            this.lblClienteDom.TabIndex = 11;
            // 
            // lblDireccionDom
            // 
            this.lblDireccionDom.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDireccionDom.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblDireccionDom.Location = new System.Drawing.Point(16, 62);
            this.lblDireccionDom.Name = "lblDireccionDom";
            this.lblDireccionDom.Size = new System.Drawing.Size(560, 20);
            this.lblDireccionDom.Text = "";
            this.lblDireccionDom.TabIndex = 12;
            // 
            // lblBarrioDom
            // 
            this.lblBarrioDom.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBarrioDom.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblBarrioDom.Location = new System.Drawing.Point(16, 82);
            this.lblBarrioDom.Name = "lblBarrioDom";
            this.lblBarrioDom.Size = new System.Drawing.Size(560, 20);
            this.lblBarrioDom.Text = "";
            this.lblBarrioDom.TabIndex = 13;
            // 
            // lblDistancia
            // 
            this.lblDistancia.AutoSize = true;
            this.lblDistancia.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblDistancia.Location = new System.Drawing.Point(16, 115);
            this.lblDistancia.Name = "lblDistancia";
            this.lblDistancia.Text = "Distancia (km)";
            this.lblDistancia.TabIndex = 14;
            // 
            // txtDistancia
            // 
            this.txtDistancia.Location = new System.Drawing.Point(120, 112);
            this.txtDistancia.MaxLength = 8;
            this.txtDistancia.Name = "txtDistancia";
            this.txtDistancia.Size = new System.Drawing.Size(80, 25);
            this.txtDistancia.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtDistancia.TextChanged += new System.EventHandler(this.txtDistancia_TextChanged);
            this.txtDistancia.TabIndex = 15;
            // 
            // lblNotaDistancia
            // 
            this.lblNotaDistancia.AutoSize = true;
            this.lblNotaDistancia.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNotaDistancia.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblNotaDistancia.Location = new System.Drawing.Point(210, 116);
            this.lblNotaDistancia.Name = "lblNotaDistancia";
            this.lblNotaDistancia.Text = "";
            this.lblNotaDistancia.TabIndex = 16;
            // 
            // lnSeparador
            // 
            this.lnSeparador.BackColor = System.Drawing.Color.FromArgb(225, 230, 238);
            this.lnSeparador.Location = new System.Drawing.Point(16, 148);
            this.lnSeparador.Name = "lnSeparador";
            this.lnSeparador.Size = new System.Drawing.Size(560, 1);
            this.lnSeparador.TabIndex = 17;
            // 
            // lblTitPeso
            // 
            this.lblTitPeso.AutoSize = true;
            this.lblTitPeso.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitPeso.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblTitPeso.Location = new System.Drawing.Point(16, 158);
            this.lblTitPeso.Name = "lblTitPeso";
            this.lblTitPeso.Text = "Peso del pedido (w)";
            this.lblTitPeso.TabIndex = 18;
            // 
            // lblPeso
            // 
            this.lblPeso.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPeso.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lblPeso.Location = new System.Drawing.Point(16, 172);
            this.lblPeso.Name = "lblPeso";
            this.lblPeso.Size = new System.Drawing.Size(270, 22);
            this.lblPeso.Text = "-";
            this.lblPeso.TabIndex = 19;
            // 
            // lblTitCosto
            // 
            this.lblTitCosto.AutoSize = true;
            this.lblTitCosto.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitCosto.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblTitCosto.Location = new System.Drawing.Point(300, 158);
            this.lblTitCosto.Name = "lblTitCosto";
            this.lblTitCosto.Text = "Costo del domicilio C(d,w)";
            this.lblTitCosto.TabIndex = 20;
            // 
            // lblCostoDomicilio
            // 
            this.lblCostoDomicilio.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCostoDomicilio.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lblCostoDomicilio.Location = new System.Drawing.Point(300, 172);
            this.lblCostoDomicilio.Name = "lblCostoDomicilio";
            this.lblCostoDomicilio.Size = new System.Drawing.Size(270, 22);
            this.lblCostoDomicilio.Text = "-";
            this.lblCostoDomicilio.TabIndex = 21;
            // 
            // lblTitPorKm
            // 
            this.lblTitPorKm.AutoSize = true;
            this.lblTitPorKm.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitPorKm.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblTitPorKm.Location = new System.Drawing.Point(16, 196);
            this.lblTitPorKm.Name = "lblTitPorKm";
            this.lblTitPorKm.Text = "Por cada km adicional  ∂C/∂d";
            this.lblTitPorKm.TabIndex = 22;
            // 
            // lblPorKm
            // 
            this.lblPorKm.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPorKm.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lblPorKm.Location = new System.Drawing.Point(16, 210);
            this.lblPorKm.Name = "lblPorKm";
            this.lblPorKm.Size = new System.Drawing.Size(270, 22);
            this.lblPorKm.Text = "-";
            this.lblPorKm.TabIndex = 23;
            // 
            // lblTitPorKg
            // 
            this.lblTitPorKg.AutoSize = true;
            this.lblTitPorKg.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitPorKg.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblTitPorKg.Location = new System.Drawing.Point(300, 196);
            this.lblTitPorKg.Name = "lblTitPorKg";
            this.lblTitPorKg.Text = "Por cada kg adicional  ∂C/∂w";
            this.lblTitPorKg.TabIndex = 24;
            // 
            // lblPorKg
            // 
            this.lblPorKg.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPorKg.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lblPorKg.Location = new System.Drawing.Point(300, 210);
            this.lblPorKg.Name = "lblPorKg";
            this.lblPorKg.Size = new System.Drawing.Size(270, 22);
            this.lblPorKg.Text = "-";
            this.lblPorKg.TabIndex = 25;
            // 
            // btnDespachar
            // 
            this.btnDespachar.BackColor = System.Drawing.Color.FromArgb(42, 120, 214);
            this.btnDespachar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDespachar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDespachar.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDespachar.ForeColor = System.Drawing.Color.White;
            this.btnDespachar.Location = new System.Drawing.Point(330, 418);
            this.btnDespachar.Name = "btnDespachar";
            this.btnDespachar.Size = new System.Drawing.Size(150, 32);
            this.btnDespachar.Text = "Despachar";
            this.btnDespachar.UseVisualStyleBackColor = false;
            this.btnDespachar.Click += new System.EventHandler(this.btnDespachar_Click);
            this.btnDespachar.Enabled = false;
            this.btnDespachar.TabIndex = 26;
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
            this.btnCancelar.Location = new System.Drawing.Point(486, 418);
            this.btnCancelar.Name = "btnCancelar";
            this.btnCancelar.Size = new System.Drawing.Size(120, 32);
            this.btnCancelar.Text = "Cancelar";
            this.btnCancelar.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnCancelar.UseVisualStyleBackColor = false;
            this.btnCancelar.Click += new System.EventHandler(this.btnCancelar_Click);
            this.btnCancelar.TabIndex = 27;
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
            this.pnlEncabezado.TabIndex = 28;
            // 
            // picIcono
            // 
            this.picIcono.Image = global::SIGLO360.Properties.Resources.despachar32;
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
            this.lblTitulo.Text = "Despachar pedido";
            this.lblTitulo.TabIndex = 30;
            // 
            // lblSubtitulo
            // 
            this.lblSubtitulo.AutoSize = true;
            this.lblSubtitulo.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSubtitulo.ForeColor = System.Drawing.Color.FromArgb(169, 180, 207);
            this.lblSubtitulo.Location = new System.Drawing.Point(60, 32);
            this.lblSubtitulo.Name = "lblSubtitulo";
            this.lblSubtitulo.Text = "Elija si el pedido se entrega en la tienda o a domicilio";
            this.lblSubtitulo.TabIndex = 31;
            // 
            // errorProvider1
            // 
            this.errorProvider1.BlinkStyle = System.Windows.Forms.ErrorBlinkStyle.NeverBlink;
            this.errorProvider1.ContainerControl = this;
            // 
            // FrmDespacho
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(243, 245, 249);
            this.ClientSize = new System.Drawing.Size(620, 464);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Name = "FrmDespacho";
            this.Text = "Despachar pedido";
            this.CancelButton = this.btnCancelar;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Load += new System.EventHandler(this.FrmDespacho_Load);
            this.Controls.Add(this.pnlModalidad);
            this.Controls.Add(this.lblElija);
            this.Controls.Add(this.pnlTienda);
            this.Controls.Add(this.pnlDomicilio);
            this.Controls.Add(this.btnDespachar);
            this.Controls.Add(this.btnCancelar);
            this.Controls.Add(this.pnlEncabezado);
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picIcono)).EndInit();
            this.pnlEncabezado.ResumeLayout(false);
            this.pnlEncabezado.PerformLayout();
            this.lnSeparador.ResumeLayout(false);
            this.lnSeparador.PerformLayout();
            this.pnlDomicilio.ResumeLayout(false);
            this.pnlDomicilio.PerformLayout();
            this.pnlTienda.ResumeLayout(false);
            this.pnlTienda.PerformLayout();
            this.pnlModalidad.ResumeLayout(false);
            this.pnlModalidad.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnlModalidad;
        private System.Windows.Forms.Label lblSeccionModalidad;
        private System.Windows.Forms.RadioButton rdbTienda;
        private System.Windows.Forms.RadioButton rdbDomicilio;
        private System.Windows.Forms.Label lblElija;
        private System.Windows.Forms.Panel pnlTienda;
        private System.Windows.Forms.Label lblSeccionTienda;
        private System.Windows.Forms.Label lblInfoTienda;
        private System.Windows.Forms.Panel pnlDomicilio;
        private System.Windows.Forms.Label lblSeccionDomicilio;
        private System.Windows.Forms.Label lblFormula;
        private System.Windows.Forms.Label lblClienteDom;
        private System.Windows.Forms.Label lblDireccionDom;
        private System.Windows.Forms.Label lblBarrioDom;
        private System.Windows.Forms.Label lblDistancia;
        private System.Windows.Forms.TextBox txtDistancia;
        private System.Windows.Forms.Label lblNotaDistancia;
        private System.Windows.Forms.Panel lnSeparador;
        private System.Windows.Forms.Label lblTitPeso;
        private System.Windows.Forms.Label lblPeso;
        private System.Windows.Forms.Label lblTitCosto;
        private System.Windows.Forms.Label lblCostoDomicilio;
        private System.Windows.Forms.Label lblTitPorKm;
        private System.Windows.Forms.Label lblPorKm;
        private System.Windows.Forms.Label lblTitPorKg;
        private System.Windows.Forms.Label lblPorKg;
        private System.Windows.Forms.Button btnDespachar;
        private System.Windows.Forms.Button btnCancelar;
        private System.Windows.Forms.Panel pnlEncabezado;
        private System.Windows.Forms.PictureBox picIcono;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblSubtitulo;
        private System.Windows.Forms.ErrorProvider errorProvider1;
    }
}
