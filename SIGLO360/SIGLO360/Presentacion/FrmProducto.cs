using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using SIGLO360.Domain;
using SIGLO360.EstructurasDatos;
using SIGLO360.Infraestructure;
using SIGLO360.Tools;

namespace SIGLO360.Presentacion
{
    public partial class FrmProducto : Form
    {
        private RepositoryProducto repositorio;
        private DoubleLinkedList<Producto> lista = new DoubleLinkedList<Producto>();
        private RepositoryLote lotes;          // para borrar los lotes de un producto eliminado
        private bool hasChange = false;

        private enum Modo { Consulta, Nuevo, Edicion }
        private Modo modo = Modo.Consulta;

        // Colores para diferenciar un campo bloqueado de uno que se puede escribir
        private static readonly Color FondoBloqueado = Color.FromArgb(241, 245, 249);
        private static readonly Color FondoEditable = Color.White;

        public FrmProducto()
        {
            InitializeComponent();
        }

        // Al cambiar HasChange se activa o desactiva el boton Guardar
        private bool HasChange
        {
            get { return hasChange; }
            set
            {
                hasChange = value;
                Text = value ? "Productos *" : "Productos";
                lblTitulo.Text = value ? "Productos  (sin guardar)" : "Productos";
                ActualizarBotones();
            }
        }

        private void FrmProducto_Load(object sender, EventArgs e)
        {
            repositorio = RepositoryProducto.GetInstance();
            lotes = RepositoryLote.GetInstance();

            Tool.EstilizarTabla(dgvProductos);
            colPrecio.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            colMinimo.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            colPeso.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            colMedidas.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            LlenarCombos();
            lista.GetData(repositorio.GetAll());
            LlenarTabla();
            MostrarActual();
        }

        // Si en Inventario o en Pedidos cambiaron las unidades, se refresca el resumen de abajo
        private void FrmProducto_Activated(object sender, EventArgs e)
        {
            if (repositorio != null && modo == Modo.Consulta)
            {
                LlenarTabla();
                MostrarActual();
            }
        }

        // MOSTRAR DATOS
        private void LlenarCombos()
        {
            string categoria = cboCategoria.Text;
            string zona = cboZona.Text;

            cboCategoria.Items.Clear();
            foreach (string c in repositorio.Categorias())
                cboCategoria.Items.Add(c);

            // Las zonas salen de los productos y tambien de las estanterias
            List<string> zonas = repositorio.Zonas();
            foreach (string z in RepositoryEstanteria.GetInstance().Zonas())
                Tool.AgregarSinRepetir(zonas, z);
            zonas.Sort();

            cboZona.Items.Clear();
            foreach (string z in zonas)
                cboZona.Items.Add(z);

            cboCategoria.Text = categoria;
            cboZona.Text = zona;
        }

        // Llena la tabla con los productos del catalogo (aplicando la busqueda)
        private void LlenarTabla()
        {
            string buscado = txtBuscar.Text.Trim().ToLower();
            dgvProductos.Rows.Clear();

            foreach (Producto p in repositorio.GetAll())
            {
                if (buscado != "" && !p.Id.ToLower().Contains(buscado) && !p.Nombre.ToLower().Contains(buscado))
                    continue;

                string medidas = Tool.Numero(p.LargoCm) + " × " + Tool.Numero(p.AnchoCm) + " × " + Tool.Numero(p.AltoCm);
                int fila = dgvProductos.Rows.Add(p.Id, p.Nombre, p.Categoria, Tool.Moneda(p.Precio),
                                                 p.StockMinimo, p.Zona, Tool.Numero(p.PesoKg), medidas);
                dgvProductos.Rows[fila].Tag = p;
            }

            lblConteo.Text = dgvProductos.Rows.Count + " de " + repositorio.Count + " productos";
        }

        // Pasa el producto actual de la lista a los controles y deja el formulario en modo Consulta
        private void MostrarActual()
        {
            errorProvider1.Clear();

            if (lista.Current == null)
            {
                LimpiarCampos();
                lblPosicion.Text = "0 / 0";
            }
            else
            {
                Producto p = lista.Current.Value;
                txtCodigo.Text = p.Id;
                txtNombre.Text = p.Nombre;
                cboCategoria.Text = p.Categoria;
                cboZona.Text = p.Zona;
                txtPrecio.Text = p.Precio.ToString("#,##0.##", Configuracion.Cultura);
                txtStockMinimo.Text = p.StockMinimo.ToString();
                txtPeso.Text = Tool.Numero(p.PesoKg);
                txtLargo.Text = Tool.Numero(p.LargoCm);
                txtAncho.Text = Tool.Numero(p.AnchoCm);
                txtAlto.Text = Tool.Numero(p.AltoCm);
                lblPosicion.Text = (lista.CurrentIndex + 1) + " / " + lista.Count;

                // Solo como referencia: las unidades se consultan y se cambian en Inventario
                Existencia ex = ConsultaInventario.De(p);
                lblInfo.Text = "En inventario: " + ex.StockFisico + " unidades  ·  disponibles para vender: " + ex.Disponible + "\n" +
                               "Estado: " + ex.Estado + "  ·  próximo vencimiento: " +
                               (ex.ProximoVencimiento.HasValue ? ex.ProximoVencimiento.Value.ToString("dd/MM/yyyy") : "—");

                SeleccionarEnTabla(p);
            }
            CambiarModo(Modo.Consulta);
        }

        private void SeleccionarEnTabla(Producto p)
        {
            dgvProductos.ClearSelection();
            foreach (DataGridViewRow fila in dgvProductos.Rows)
            {
                if (fila.Tag == p)
                {
                    fila.Selected = true;
                    dgvProductos.CurrentCell = fila.Cells[0];
                    break;
                }
            }
        }

        private void LimpiarCampos()
        {
            txtCodigo.Text = "";
            txtNombre.Text = "";
            cboCategoria.Text = "";
            cboZona.Text = "";
            txtPrecio.Text = "";
            txtStockMinimo.Text = "";
            txtPeso.Text = "";
            txtLargo.Text = "";
            txtAncho.Text = "";
            txtAlto.Text = "";
            lblInfo.Text = "";
        }

        // MODOS: CONSULTA / NUEVO / EDICION
        // Bloquea o desbloquea los campos segun el modo, en Consulta ningun dato se puede escribir
        private void CambiarModo(Modo nuevoModo)
        {
            modo = nuevoModo;
            bool editable = modo != Modo.Consulta;

            TextBox[] cajas = { txtNombre, txtPrecio, txtStockMinimo, txtPeso, txtLargo, txtAncho, txtAlto };
            foreach (TextBox caja in cajas)
            {
                caja.ReadOnly = !editable;
                caja.BackColor = editable ? FondoEditable : FondoBloqueado;
                caja.TabStop = editable;
            }
            cboCategoria.Enabled = editable;
            cboZona.Enabled = editable;

            // Mientras se escribe no se puede cambiar de producto
            dgvProductos.Enabled = !editable;
            txtBuscar.Enabled = !editable;

            if (modo == Modo.Nuevo)
            {
                lblModo.Text = "Producto nuevo";
                lblModo.ForeColor = Color.FromArgb(21, 128, 61);
            }
            else if (modo == Modo.Edicion)
            {
                lblModo.Text = "Modificando";
                lblModo.ForeColor = Color.FromArgb(180, 83, 9);
            }
            else
            {
                lblModo.Text = "Consulta";
                lblModo.ForeColor = Color.FromArgb(100, 116, 139);
            }

            ActualizarBotones();
        }

        private void ActualizarBotones()
        {
            bool consulta = modo == Modo.Consulta;
            bool hayActual = lista.Current != null && consulta;

            btnNuevo.Enabled = consulta;
            btnAgregar.Enabled = modo == Modo.Nuevo;
            btnModificar.Enabled = hayActual;
            btnEliminar.Enabled = hayActual;
            btnCancelar.Enabled = !consulta;

            // Guardar en Edicion confirma los cambios, en Consulta escribe lo pendiente en el archivo
            btnGuardar.Enabled = modo == Modo.Edicion || (consulta && HasChange);

            bool navegar = consulta && lista.Count > 0;
            btnPrimero.Enabled = navegar;
            btnAnterior.Enabled = navegar;
            btnSiguiente.Enabled = navegar;
            btnUltimo.Enabled = navegar;
            btnBuscar.Enabled = consulta;
        }

        private void Mensaje(string texto)
        {
            FrmPrincipal principal = MdiParent as FrmPrincipal;
            if (principal != null)
                principal.MostrarMensaje(texto);
        }

        // VALIDACION
        // Revisa los campos y marca con el ErrorProvider los que esten mal
        // Si todo esta bien devuelve el producto con los datos escritos, si no, null.
        private Producto LeerFormulario()
        {
            errorProvider1.Clear();
            bool ok = true;

            if (!Tool.EsTextoValido(txtNombre.Text))
            {
                errorProvider1.SetError(txtNombre, "Escriba el nombre (no use ; | ni :)");
                ok = false;
            }
            if (!Tool.EsTextoValido(cboCategoria.Text))
            {
                errorProvider1.SetError(cboCategoria, "Escriba o elija una categoría");
                ok = false;
            }
            if (!Tool.EsTextoValido(cboZona.Text))
            {
                errorProvider1.SetError(cboZona, "Escriba o elija la zona de la tienda");
                ok = false;
            }

            // Precio en pesos: acepta "4200", "4.200" o "$4.200"
            decimal precio;
            if (!decimal.TryParse(txtPrecio.Text, NumberStyles.Currency, Configuracion.Cultura, out precio) || precio <= 0)
            {
                errorProvider1.SetError(txtPrecio, "El precio debe ser un número mayor que cero");
                ok = false;
            }

            int minimo;
            if (!LeerEntero(txtStockMinimo.Text, out minimo))
            {
                errorProvider1.SetError(txtStockMinimo, "El mínimo debe ser un número entero, positivo o cero");
                ok = false;
            }

            double peso;
            if (!Tool.LeerNumeroNoNegativo(txtPeso.Text, out peso))
            {
                errorProvider1.SetError(txtPeso, "El peso debe ser un número positivo o cero (kg)");
                ok = false;
            }

            double largo, ancho, alto;
            bool largoOk = Tool.LeerNumeroNoNegativo(txtLargo.Text, out largo);
            bool anchoOk = Tool.LeerNumeroNoNegativo(txtAncho.Text, out ancho);
            bool altoOk = Tool.LeerNumeroNoNegativo(txtAlto.Text, out alto);
            if (!largoOk || !anchoOk || !altoOk || largo <= 0 || ancho <= 0 || alto <= 0)
            {
                errorProvider1.SetError(txtAlto, "Las tres medidas deben ser números mayores que cero (cm)");
                ok = false;
            }

            // Que no se repita el nombre en otro producto
            foreach (Producto p in repositorio.GetAll())
            {
                if (p.Id != txtCodigo.Text && p.Nombre.Trim().ToLower() == txtNombre.Text.Trim().ToLower())
                {
                    errorProvider1.SetError(txtNombre, "Ya existe un producto con ese nombre (" + p.Id + ")");
                    ok = false;
                    break;
                }
            }

            if (!ok)
                return null;

            // Solo datos del catalogo: las unidades y fechas son lotes (Inventario)
            return new Producto(txtCodigo.Text, txtNombre.Text.Trim(), cboCategoria.Text.Trim(), precio, minimo,
                                cboZona.Text.Trim(), largo, ancho, alto, peso);
        }

        // Numero entero positivo o cero (acepta "1.000")
        private bool LeerEntero(string texto, out int valor)
        {
            return int.TryParse(texto.Trim(), NumberStyles.Integer | NumberStyles.AllowThousands, Configuracion.Cultura, out valor) && valor >= 0;
        }


        // NAVEGACION (lista doblemente enlazada)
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

        private void dgvProductos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || modo != Modo.Consulta)
                return;

            Producto p = dgvProductos.Rows[e.RowIndex].Tag as Producto;
            if (p != null && lista.MoverA(p))
                MostrarActual();
        }


        // CRUD
        // Formulario vacio para registrar un producto del catalogo (precio, minimo, peso, medidas)
        private void btnNuevo_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
            errorProvider1.Clear();
            txtCodigo.Text = repositorio.GenerarCodigo();
            txtStockMinimo.Text = "5";
            dgvProductos.ClearSelection();
            lblPosicion.Text = "Nuevo";
            CambiarModo(Modo.Nuevo);
            txtNombre.Focus();
            Mensaje("Escriba los datos del producto " + txtCodigo.Text + " y presione Agregar (o Cancelar)");
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            if (modo != Modo.Nuevo)
                return;

            Producto nuevo = LeerFormulario();
            if (nuevo == null)
                return;

            try
            {
                repositorio.Add(nuevo);        // lanza excepcion si el codigo ya existe
                lista.Add(nuevo);              // queda como registro actual
                HasChange = true;

                LlenarCombos();
                LlenarTabla();
                MostrarActual();
                Mensaje("Producto " + nuevo.Id + " agregado al catálogo. Presione Guardar; luego registre sus unidades en Inventario");
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "No se pudo agregar", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // Desbloquea los campos del producto actual para modificarlos
        private void btnModificar_Click(object sender, EventArgs e)
        {
            if (lista.Current == null || modo != Modo.Consulta)
                return;

            CambiarModo(Modo.Edicion);
            txtNombre.Focus();
            Mensaje("Modifique los datos de " + lista.Current.Value.Nombre + " y presione Guardar (o Cancelar)");
        }

        // Descarta lo que se escribio y vuelve a mostrar los datos anteriores
        private void btnCancelar_Click(object sender, EventArgs e)
        {
            if (modo == Modo.Consulta)
                return;

            MostrarActual();        // vuelve a leer el producto actual 
            Mensaje("Edición cancelada");
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (lista.Current == null || modo != Modo.Consulta)
                return;

            Producto p = lista.Current.Value;

            // Regla: no se borra un producto que esta en un pedido sin entregar
            if (RepositoryPedido.GetInstance().ProductoEnPedidosActivos(p.Id))
            {
                MessageBox.Show("El producto " + p.Nombre + " está en pedidos pendientes o despachados.\n" +
                                "Entregue o cancele esos pedidos antes de eliminarlo.",
                                "No se puede eliminar", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult respuesta = MessageBox.Show("¿Eliminar el producto " + p.Id + " - " + p.Nombre + "?",
                                                     "Eliminar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (respuesta != DialogResult.Yes)
                return;

            repositorio.Delete(p.Id);
            lotes.EliminarDeProducto(p.Id);    // sus lotes del inventario tambien se eliminan
            lista.Delete();
            HasChange = true;

            LlenarTabla();
            MostrarActual();
            Mensaje("Producto " + p.Id + " eliminado. Recuerde presionar Guardar");
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (modo == Modo.Edicion)
                GuardarEdicion();
            else
                Guardar();
        }

        // Confirma los cambios del modo Edicion y los escribe en el archivo
        private void GuardarEdicion()
        {
            Producto modificado = LeerFormulario();
            if (modificado == null)
                return;

            try
            {
                repositorio.Update(modificado);
                lista.UpdateCurrent(modificado);
                Guardar();                      // escribe el archivo (y lo que hubiera pendiente)

                LlenarCombos();
                LlenarTabla();
                MostrarActual();
                Mensaje("Producto " + modificado.Id + " modificado y guardado");
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "No se pudo modificar", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // Escribe la lista de productos en el archivo (Commit)
        private void Guardar()
        {
            try
            {
                repositorio.Commit();
                lotes.Commit();                 // los lotes se guardan junto con los productos
                HasChange = false;
                Mensaje("Cambios guardados en " + System.IO.Path.GetFileName(Configuracion.ArchivoProductos) + " y " +
                        System.IO.Path.GetFileName(Configuracion.ArchivoLotes));

                FrmPrincipal principal = MdiParent as FrmPrincipal;
                if (principal != null)
                    principal.ActualizarResumen();
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo guardar el archivo:\n" + ex.Message, "Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        //  BUSQUEDA
        private void btnBuscar_Click(object sender, EventArgs e)
        {
            if (modo != Modo.Consulta)
                return;

            LlenarTabla();

            if (txtBuscar.Text.Trim() == "")
            {
                Mensaje("Mostrando todos los productos");
                return;
            }

            if (dgvProductos.Rows.Count == 0)
            {
                Mensaje("No se encontró ningún producto con \"" + txtBuscar.Text + "\"");
                return;
            }

            // Se muestra el primer resultado en el formulario
            Producto primero = dgvProductos.Rows[0].Tag as Producto;
            lista.MoverA(primero);
            MostrarActual();
            Mensaje(dgvProductos.Rows.Count + " producto(s) encontrados");
        }

        private void txtBuscar_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                btnBuscar_Click(sender, e);
            }
        }

        //  CERRAR
        private void FrmProducto_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (modo != Modo.Consulta)
            {
                DialogResult salir = MessageBox.Show("Está registrando o modificando un producto.\n¿Salir sin guardar esos datos?",
                                                     "Productos", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (salir != DialogResult.Yes)
                {
                    e.Cancel = true;
                    return;
                }
            }

            if (!HasChange)
                return;

            DialogResult respuesta = MessageBox.Show("Hay cambios sin guardar en los productos.\n¿Desea guardarlos?",
                                                     "Productos", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
            if (respuesta == DialogResult.Yes)
                Guardar();
            else if (respuesta == DialogResult.No)
            {
                repositorio.DescartarCambios();     
                lotes.DescartarCambios();
            }
            else
                e.Cancel = true;
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void txtBuscar_Click(object sender, EventArgs e)
        {

        }

        private void lblBuscar_Click(object sender, EventArgs e)
        {

        }
    }
}
