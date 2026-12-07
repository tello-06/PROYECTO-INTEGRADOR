namespace SIGLO360.Presentacion
{
    partial class FrmFactura
    {
        /// Variable del diseñador necesaria
        private System.ComponentModel.IContainer components = null;

        // Limpiar los recursos que se estén usando

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.pnlAviso = new System.Windows.Forms.Panel();
            this.picAviso = new System.Windows.Forms.PictureBox();
            this.lblAviso = new System.Windows.Forms.Label();
            this.lblAvisoDetalle = new System.Windows.Forms.Label();
            this.pnlBotones = new System.Windows.Forms.Panel();
            this.btnCerrar = new System.Windows.Forms.Button();
            this.pnlFondo = new System.Windows.Forms.Panel();
            this.pnlHoja = new System.Windows.Forms.Panel();
            this.pnlAviso.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picAviso)).BeginInit();
            this.pnlBotones.SuspendLayout();
            this.pnlFondo.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlAviso
            // 
            this.pnlAviso.BackColor = System.Drawing.Color.FromArgb(21, 128, 61);
            this.pnlAviso.Controls.Add(this.picAviso);
            this.pnlAviso.Controls.Add(this.lblAviso);
            this.pnlAviso.Controls.Add(this.lblAvisoDetalle);
            this.pnlAviso.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlAviso.Location = new System.Drawing.Point(0, 0);
            this.pnlAviso.Name = "pnlAviso";
            this.pnlAviso.Size = new System.Drawing.Size(800, 58);
            this.pnlAviso.TabIndex = 0;
            // 
            // picAviso
            // 
            this.picAviso.Image = global::SIGLO360.Properties.Resources.despachar32;
            this.picAviso.Location = new System.Drawing.Point(16, 13);
            this.picAviso.Name = "picAviso";
            this.picAviso.Size = new System.Drawing.Size(32, 32);
            this.picAviso.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picAviso.TabIndex = 0;
            this.picAviso.TabStop = false;
            // 
            // lblAviso
            // 
            this.lblAviso.AutoSize = true;
            this.lblAviso.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAviso.ForeColor = System.Drawing.Color.White;
            this.lblAviso.Location = new System.Drawing.Point(58, 8);
            this.lblAviso.Name = "lblAviso";
            this.lblAviso.Text = "Pedido despachado";
            this.lblAviso.TabIndex = 1;
            // 
            // lblAvisoDetalle
            // 
            this.lblAvisoDetalle.AutoSize = true;
            this.lblAvisoDetalle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAvisoDetalle.ForeColor = System.Drawing.Color.FromArgb(220, 252, 231);
            this.lblAvisoDetalle.Location = new System.Drawing.Point(60, 33);
            this.lblAvisoDetalle.Name = "lblAvisoDetalle";
            this.lblAvisoDetalle.Text = "";
            this.lblAvisoDetalle.TabIndex = 2;
            // 
            // pnlBotones
            // 
            this.pnlBotones.BackColor = System.Drawing.Color.White;
            this.pnlBotones.Controls.Add(this.btnCerrar);
            this.pnlBotones.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlBotones.Location = new System.Drawing.Point(0, 660);
            this.pnlBotones.Name = "pnlBotones";
            this.pnlBotones.Size = new System.Drawing.Size(800, 60);
            this.pnlBotones.TabIndex = 2;
            // 
            // btnCerrar
            // 
            this.btnCerrar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCerrar.BackColor = System.Drawing.Color.FromArgb(42, 120, 214);
            this.btnCerrar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCerrar.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.btnCerrar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCerrar.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCerrar.ForeColor = System.Drawing.Color.White;
            this.btnCerrar.Location = new System.Drawing.Point(646, 14);
            this.btnCerrar.Name = "btnCerrar";
            this.btnCerrar.Size = new System.Drawing.Size(140, 32);
            this.btnCerrar.Text = "Cerrar";
            this.btnCerrar.UseVisualStyleBackColor = false;
            this.btnCerrar.TabIndex = 0;
            // 
            // pnlFondo
            // 
            this.pnlFondo.AutoScroll = true;
            this.pnlFondo.BackColor = System.Drawing.Color.FromArgb(232, 236, 243);
            this.pnlFondo.Controls.Add(this.pnlHoja);
            this.pnlFondo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlFondo.Location = new System.Drawing.Point(0, 58);
            this.pnlFondo.Name = "pnlFondo";
            this.pnlFondo.Padding = new System.Windows.Forms.Padding(0, 0, 0, 20);
            this.pnlFondo.Size = new System.Drawing.Size(800, 602);
            this.pnlFondo.TabIndex = 1;
            this.pnlFondo.Resize += new System.EventHandler(this.pnlFondo_Resize);
            // 
            // pnlHoja
            // 
            this.pnlHoja.BackColor = System.Drawing.Color.White;
            this.pnlHoja.Location = new System.Drawing.Point(50, 20);
            this.pnlHoja.Name = "pnlHoja";
            this.pnlHoja.Size = new System.Drawing.Size(700, 560);
            this.pnlHoja.TabIndex = 0;
            this.pnlHoja.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlHoja_Paint);
            // 
            // FrmFactura
            // 
            this.AcceptButton = this.btnCerrar;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(232, 236, 243);
            this.CancelButton = this.btnCerrar;
            this.ClientSize = new System.Drawing.Size(800, 720);
            this.Controls.Add(this.pnlFondo);
            this.Controls.Add(this.pnlBotones);
            this.Controls.Add(this.pnlAviso);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.MinimizeBox = false;
            this.MinimumSize = new System.Drawing.Size(760, 480);
            this.Name = "FrmFactura";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Factura de venta";
            this.Load += new System.EventHandler(this.FrmFactura_Load);
            this.pnlAviso.ResumeLayout(false);
            this.pnlAviso.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picAviso)).EndInit();
            this.pnlBotones.ResumeLayout(false);
            this.pnlFondo.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion


        private System.Windows.Forms.Panel pnlAviso;
        private System.Windows.Forms.PictureBox picAviso;
        private System.Windows.Forms.Label lblAviso;
        private System.Windows.Forms.Label lblAvisoDetalle;
        private System.Windows.Forms.Panel pnlBotones;
        private System.Windows.Forms.Button btnCerrar;
        private System.Windows.Forms.Panel pnlFondo;
        private System.Windows.Forms.Panel pnlHoja;
    }
}
