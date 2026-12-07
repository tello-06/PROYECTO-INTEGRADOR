using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using SIGLO360.Domain;
using SIGLO360.EstructurasDatos;
using SIGLO360.Infraestructure;
using SIGLO360.Tools;

namespace SIGLO360.Presentacion
{
    ///
    /// CRUD de estanterias (mismo patron que FrmProducto). Ademas muestra la capacidad de
    /// cada estanteria, la ocupacion de su zona y cuantas unidades de un producto caben en ella.
    /// En la parte superior muestra una barra con el porcentaje ocupado de cada zona.
    ///
    public partial class FrmEstanteria : Form
    {
        private RepositoryEstanteria repositorio;
        private DoubleLinkedList<Estanteria> lista = new DoubleLinkedList<Estanteria>();
        private bool hasChange = false;
        private bool modoNuevo = false;

        public FrmEstanteria()
        {
            InitializeComponent();
        }

        private bool HasChange
        {
            get { return hasChange; }
            set
            {
                hasChange = value;
                btnGuardar.Enabled = value;
                Text = value ? "Estanterías *" : "Estanterías";
                lblTitulo.Text = value ? "Estanterías  (sin guardar)" : "Estanterías";
            }
        }

        private void FrmEstanteria_Load(object sender, EventArgs e)
        {
            repositorio = RepositoryEstanteria.GetInstance();

            Tool.EstilizarTabla(dgvEstanterias);
            colNiveles.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            colCapacidad.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            colOcupacion.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

            // Productos para la calculadora
            cboProductoCalc.Items.Clear();
            foreach (Producto p in RepositoryProducto.GetInstance().GetAll())
                cboProductoCalc.Items.Add(p);
            if (cboProductoCalc.Items.Count > 0)
                cboProductoCalc.SelectedIndex = 0;

            LlenarZonas();
            lista.GetData(repositorio.GetAll());
            LlenarTabla();
            MostrarActual();
        }

        // 
        //  MOSTRAR DATOS
        // 

        private void LlenarZonas()
        {
            string zona = cboZona.Text;
            List<string> zonas = repositorio.Zonas();
            foreach (string z in RepositoryProducto.GetInstance().Zonas())
                Tool.AgregarSinRepetir(zonas, z);
            zonas.Sort();

            cboZona.Items.Clear();
            foreach (string z in zonas)
                cboZona.Items.Add(z);
            cboZona.Text = zona;
        }

        private double OcupacionDeZona(string zona)
        {
            return CalculoCapacidad.PorcentajeOcupacion(zona, ConsultaInventario.Todas(),
                                                        repositorio.CapacidadDeZona(zona));
        }

        private void LlenarTabla()
        {
            dgvEstanterias.Rows.Clear();
            foreach (Estanteria est in repositorio.GetAll())
            {
                string medidas = est.LargoCm + " × " + est.ProfundidadCm + " × " + est.AltoNivelCm;
                int fila = dgvEstanterias.Rows.Add(est.Id, est.Nombre, est.Zona, medidas, est.Niveles,
                                                   est.CapacidadLitros.ToString("N0", Configuracion.Cultura) + " L",
                                                   OcupacionDeZona(est.Zona).ToString("N1", Configuracion.Cultura) + " %");
                dgvEstanterias.Rows[fila].Tag = est;
            }
            lblConteo.Text = repositorio.Count + " estanterías";
        }

        private void MostrarActual()
        {
            modoNuevo = false;
            errorProvider1.Clear();
            lblResultadoCaben.Text = "";

            if (lista.Current == null)
            {
                LimpiarCampos();
                lblPosicion.Text = "0 / 0";
            }
            else
            {
                Estanteria est = lista.Current.Value;
                txtCodigo.Text = est.Id;
                txtNombre.Text = est.Nombre;
                cboZona.Text = est.Zona;
                numLargo.Value = (decimal)est.LargoCm;
                numProfundidad.Value = (decimal)est.ProfundidadCm;
                numAltoNivel.Value = (decimal)est.AltoNivelCm;
                numNiveles.Value = est.Niveles;
                lblPosicion.Text = (lista.CurrentIndex + 1) + " / " + lista.Count;

                double ocupacion = OcupacionDeZona(est.Zona);
                lblOcupacion.Text = "Zona " + est.Zona + ": " + repositorio.CapacidadDeZona(est.Zona).ToString("N0", Configuracion.Cultura) +
                                    " cm³ en total.\nLos productos de la zona ocupan el " + ocupacion.ToString("N1", Configuracion.Cultura) + " %.";

                foreach (DataGridViewRow fila in dgvEstanterias.Rows)
                {
                    fila.Selected = fila.Tag == est;
                    if (fila.Selected)
                        dgvEstanterias.CurrentCell = fila.Cells[0];
                }
            }
            MostrarCapacidad();
            MostrarBarrasOcupacion();
            ActualizarBotones();
        }

        ///Capacidad calculada con lo que esta escrito (cambia mientras se escribe)
        private void MostrarCapacidad()
        {
            double v = (double)(numLargo.Value * numProfundidad.Value * numAltoNivel.Value * numNiveles.Value);
            lblCapacidad.Text = (v / 1000.0).ToString("N1", Configuracion.Cultura) + " L   (" +
                                v.ToString("N0", Configuracion.Cultura) + " cm³)";
        }

        private void Medidas_ValueChanged(object sender, EventArgs e)
        {
            MostrarCapacidad();
        }

        private void LimpiarCampos()
        {
            txtCodigo.Text = "";
            txtNombre.Text = "";
            cboZona.Text = "";
            numLargo.Value = 0;
            numProfundidad.Value = 0;
            numAltoNivel.Value = 0;
            numNiveles.Value = 1;
            lblOcupacion.Text = "";
        }

        private void ActualizarBotones()
        {
            bool hayActual = lista.Current != null && !modoNuevo;
            btnAgregar.Enabled = modoNuevo;
            btnModificar.Enabled = hayActual;
            btnEliminar.Enabled = hayActual;
            btnCalcularCaben.Enabled = hayActual;
        }

        private void Mensaje(string texto)
        {
            FrmPrincipal principal = MdiParent as FrmPrincipal;
            if (principal != null)
                principal.MostrarMensaje(texto);
        }

        // 
        //  BARRAS DE OCUPACION POR ZONA (parte superior)
        // 

        ///
        /// Dibuja una barra por cada zona que tiene estanterias. Cada barra es un Panel gris (el 100 %)
        /// con otro Panel de color adentro, cuyo ancho es el porcentaje ocupado de la zona.
        /// Se vuelve a dibujar al cambiar de estanteria, al agregar, modificar o eliminar y al cambiar
        /// el tamano de la ventana. La zona de la estanteria seleccionada se resalta en azul.
        ///
        private void MostrarBarrasOcupacion()
        {
            List<string> zonas = repositorio.Zonas();
            zonas.Sort();

            flpBarras.SuspendLayout();
            while (flpBarras.Controls.Count > 0)
                flpBarras.Controls[0].Dispose();     // Dispose tambien la quita de flpBarras

            if (zonas.Count > 0)
            {
                // Las barras se reparten el ancho disponible (minimo 150 px cada una)
                int separacion = 16;
                int ancho = (flpBarras.ClientSize.Width - separacion * (zonas.Count - 1)) / zonas.Count - 1;
                if (ancho < 150)
                    ancho = 150;

                string zonaActual = "";
                if (lista.Current != null && !modoNuevo)
                    zonaActual = lista.Current.Value.Zona;

                for (int i = 0; i < zonas.Count; i++)
                {
                    int margenDerecho = i < zonas.Count - 1 ? separacion : 0;
                    flpBarras.Controls.Add(CrearBarra(zonas[i], ancho, margenDerecho, zonas[i] == zonaActual));
                }
            }
            flpBarras.ResumeLayout();
        }

        ///Arma la barra de una zona: nombre, porcentaje y la barra de color
        private Panel CrearBarra(string zona, int ancho, int margenDerecho, bool esZonaActual)
        {
            double capacidad = repositorio.CapacidadDeZona(zona);          // cm3
            double porcentaje = OcupacionDeZona(zona);
            double ocupado = capacidad * porcentaje / 100.0;               // cm3

            Panel barra = new Panel();
            barra.Size = new Size(ancho, 36);
            barra.Margin = new Padding(0, 0, margenDerecho, 0);

            Label lblZona = new Label();
            lblZona.AutoSize = true;
            lblZona.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblZona.ForeColor = esZonaActual ? Color.FromArgb(42, 120, 214) : Color.FromArgb(30, 41, 59);
            lblZona.Location = new Point(0, 0);
            lblZona.Text = zona;

            Label lblPorcentaje = new Label();
            lblPorcentaje.AutoSize = false;
            lblPorcentaje.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            lblPorcentaje.ForeColor = Color.FromArgb(71, 85, 105);
            lblPorcentaje.TextAlign = ContentAlignment.TopRight;
            lblPorcentaje.Size = new Size(70, 18);
            lblPorcentaje.Location = new Point(ancho - 70, 0);
            lblPorcentaje.Text = porcentaje.ToString("N1", Configuracion.Cultura) + " %";

            // Fondo gris = 100 % de la capacidad de la zona
            Panel fondo = new Panel();
            fondo.BackColor = Color.FromArgb(226, 232, 240);
            fondo.Location = new Point(0, 22);
            fondo.Size = new Size(ancho, 10);

            // Relleno de color = parte ocupada (si pasa del 100 % la barra queda llena)
            Panel relleno = new Panel();
            relleno.BackColor = ColorDeOcupacion(porcentaje);
            relleno.Dock = DockStyle.Left;
            relleno.Width = (int)(ancho * Math.Min(porcentaje, 100) / 100.0);
            fondo.Controls.Add(relleno);

            barra.Controls.Add(lblZona);
            barra.Controls.Add(lblPorcentaje);
            barra.Controls.Add(fondo);

            // Al pasar el mouse se ven los litros ocupados y la capacidad de la zona
            string detalle = zona + ": " + (ocupado / 1000.0).ToString("N0", Configuracion.Cultura) + " L ocupados de " +
                             (capacidad / 1000.0).ToString("N0", Configuracion.Cultura) + " L";
            toolTip1.SetToolTip(barra, detalle);
            toolTip1.SetToolTip(lblZona, detalle);
            toolTip1.SetToolTip(lblPorcentaje, detalle);
            toolTip1.SetToolTip(fondo, detalle);
            toolTip1.SetToolTip(relleno, detalle);

            return barra;
        }

        ///Verde: menos del 70 %, naranja: del 70 % al 90 %, rojo: mas del 90 %
        private Color ColorDeOcupacion(double porcentaje)
        {
            if (porcentaje > Configuracion.OcupacionAlta)
                return Color.FromArgb(220, 60, 60);
            if (porcentaje >= Configuracion.OcupacionMedia)
                return Color.FromArgb(234, 150, 30);
            return Color.FromArgb(34, 160, 90);
        }

        private void flpBarras_Resize(object sender, EventArgs e)
        {
            if (repositorio != null)
                MostrarBarrasOcupacion();       // las barras se reparten el nuevo ancho
        }

        // 
        //  VALIDACION
        // 

        private bool Validar()
        {
            errorProvider1.Clear();
            bool ok = true;

            if (!Tool.EsTextoValido(txtNombre.Text))
            {
                errorProvider1.SetError(txtNombre, "Escriba el nombre (no use ; | ni :)");
                ok = false;
            }
            if (!Tool.EsTextoValido(cboZona.Text))
            {
                errorProvider1.SetError(cboZona, "Escriba o elija la zona");
                ok = false;
            }
            if (numLargo.Value <= 0)
            {
                errorProvider1.SetError(numLargo, "El largo debe ser mayor que cero");
                ok = false;
            }
            if (numProfundidad.Value <= 0)
            {
                errorProvider1.SetError(numProfundidad, "La profundidad debe ser mayor que cero");
                ok = false;
            }
            if (numAltoNivel.Value <= 0)
            {
                errorProvider1.SetError(numAltoNivel, "El alto debe ser mayor que cero");
                ok = false;
            }
            return ok;
        }

        private Estanteria LeerFormulario()
        {
            return new Estanteria(txtCodigo.Text, txtNombre.Text.Trim(), cboZona.Text.Trim(),
                                  (double)numLargo.Value, (double)numProfundidad.Value,
                                  (double)numAltoNivel.Value, (int)numNiveles.Value);
        }

        // 
        //  NAVEGACION
        // 

        private void btnPrimero_Click(object sender, EventArgs e)
        {
            lista.First();
            MostrarActual();
        }

        private void btnAnterior_Click(object sender, EventArgs e)
        {
            lista.Back();
            MostrarActual();
        }

        private void btnSiguiente_Click(object sender, EventArgs e)
        {
            lista.Next();
            MostrarActual();
        }

        private void btnUltimo_Click(object sender, EventArgs e)
        {
            lista.Last();
            MostrarActual();
        }

        private void dgvEstanterias_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            Estanteria est = dgvEstanterias.Rows[e.RowIndex].Tag as Estanteria;
            if (est != null && lista.MoverA(est))
                MostrarActual();
        }

        // 
        //  CRUD
        // 

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
            errorProvider1.Clear();
            txtCodigo.Text = repositorio.GenerarCodigo();
            numNiveles.Value = 4;
            modoNuevo = true;
            ActualizarBotones();
            dgvEstanterias.ClearSelection();
            lblPosicion.Text = "Nuevo";
            txtNombre.Focus();
            Mensaje("Escriba los datos de la estantería " + txtCodigo.Text + " y presione Agregar");
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            if (!Validar())
                return;

            try
            {
                Estanteria nueva = LeerFormulario();
                repositorio.Add(nueva);
                lista.Add(nueva);
                HasChange = true;

                LlenarZonas();
                LlenarTabla();
                MostrarActual();
                Mensaje("Estantería " + nueva.Id + " agregada. Recuerde presionar Guardar");
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "No se pudo agregar", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            if (lista.Current == null || !Validar())
                return;

            try
            {
                Estanteria modificada = LeerFormulario();
                repositorio.Update(modificada);
                lista.UpdateCurrent(modificada);
                HasChange = true;

                LlenarZonas();
                LlenarTabla();
                MostrarActual();
                Mensaje("Estantería " + modificada.Id + " modificada. Recuerde presionar Guardar");
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "No se pudo modificar", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (lista.Current == null)
                return;

            Estanteria est = lista.Current.Value;
            DialogResult respuesta = MessageBox.Show("¿Eliminar la estantería " + est.Id + " - " + est.Nombre + "?",
                                                     "Eliminar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (respuesta != DialogResult.Yes)
                return;

            repositorio.Delete(est.Id);
            lista.Delete();
            HasChange = true;

            LlenarTabla();
            MostrarActual();
            Mensaje("Estantería " + est.Id + " eliminada. Recuerde presionar Guardar");
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            Guardar();
        }

        private void Guardar()
        {
            try
            {
                repositorio.Commit();
                HasChange = false;
                Mensaje("Cambios guardados en " + System.IO.Path.GetFileName(Configuracion.ArchivoEstanterias));
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo guardar el archivo:\n" + ex.Message, "Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // 
        //  CALCULOS
        // 

        private void btnCalcularCaben_Click(object sender, EventArgs e)
        {
            Producto producto = cboProductoCalc.SelectedItem as Producto;
            if (lista.Current == null || producto == null)
                return;

            string acomodo;
            int unidades = CalculoCapacidad.UnidadesQueCaben(producto, lista.Current.Value, out acomodo);

            if (unidades == 0)
                lblResultadoCaben.Text = "La caja de " + producto.Nombre + " no cabe en esta estantería.";
            else
                lblResultadoCaben.Text = "Caben " + unidades + " unidades.\n" + acomodo + ", " +
                                         lista.Current.Value.Niveles + " niveles.";
        }

        // 
        //  CERRAR
        // 

        private void FrmEstanteria_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (!HasChange)
                return;

            DialogResult respuesta = MessageBox.Show("Hay cambios sin guardar en las estanterías.\n¿Desea guardarlos?",
                                                     "Estanterías", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
            if (respuesta == DialogResult.Yes)
                Guardar();
            else if (respuesta == DialogResult.No)
                repositorio.DescartarCambios();
            else
                e.Cancel = true;
        }

        ///Boton "Cerrar" del encabezado (FormClosing pregunta si hay cambios sin guardar)
        private void btnCerrar_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
