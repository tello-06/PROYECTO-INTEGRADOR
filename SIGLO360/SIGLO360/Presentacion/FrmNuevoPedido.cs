using System;
using System.Collections.Generic;
using System.Windows.Forms;
using SIGLO360.Domain;
using SIGLO360.Infraestructure;
using SIGLO360.Tools;

namespace SIGLO360.Presentacion
{
    ///
    /// Ventana de dialogo para registrar un pedido a domicilio.
    /// Si todo esta bien devuelve DialogResult.OK y el pedido queda en PedidoCreado.
    ///
    public partial class FrmNuevoPedido : Form
    {
        private RepositoryPedido repositorio;
        private Pedido pedido = new Pedido();

        public Pedido PedidoCreado { get; private set; }

        public FrmNuevoPedido()
        {
            InitializeComponent();
        }

        private void FrmNuevoPedido_Load(object sender, EventArgs e)
        {
            repositorio = RepositoryPedido.GetInstance();
            pedido.Id = repositorio.GenerarCodigo();
            lblTitulo.Text = "Nuevo pedido " + pedido.Id;

            Tool.EstilizarTabla(dgvItems);
            colCantidad.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            colPrecio.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            colSubtotal.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

            // Version 14: solo se ofrecen los productos con unidades DISPONIBLES en el inventario
            // (los agotados, vencidos o ya apartados en otros pedidos no aparecen). Ordenados por nombre.
            List<Producto> productos = new List<Producto>();
            foreach (Producto p in RepositoryProducto.GetInstance().GetAll())
            {
                if (repositorio.StockDisponible(p) > 0)
                    productos.Add(p);
            }
            productos.Sort((a, b) => a.Nombre.CompareTo(b.Nombre));
            foreach (Producto p in productos)
                cboProducto.Items.Add(p);
            if (cboProducto.Items.Count > 0)
                cboProducto.SelectedIndex = 0;
            else
                lblDisponible.Text = "No hay productos disponibles en el inventario";

            // Barrios usados en pedidos anteriores (se puede escribir uno nuevo)
            List<string> barrios = new List<string>();
            foreach (Pedido p in repositorio.GetAll())
                Tool.AgregarSinRepetir(barrios, p.Barrio);
            barrios.Sort();
            foreach (string b in barrios)
                cboBarrio.Items.Add(b);

            RefrescarItems();
        }

        ///Unidades que todavia se pueden pedir (descontando lo que ya va en este pedido)
        private int DisponibleParaEstePedido(Producto producto)
        {
            int disponible = repositorio.StockDisponible(producto);
            foreach (DetallePedido d in pedido.Detalles)
            {
                if (d.ProductoId == producto.Id)
                    disponible = disponible - d.Cantidad;
            }
            return disponible;
        }

        private void cboProducto_SelectedIndexChanged(object sender, EventArgs e)
        {
            Producto producto = cboProducto.SelectedItem as Producto;
            if (producto == null)
                return;

            lblDisponible.Text = "Precio " + Tool.Moneda(producto.Precio) + "  ·  disponibles: " + DisponibleParaEstePedido(producto);
            errorProvider1.SetError(numCantidad, "");
        }

        private void RefrescarItems()
        {
            dgvItems.Rows.Clear();
            foreach (DetallePedido d in pedido.Detalles)
                dgvItems.Rows.Add(d.NombreProducto, d.Cantidad, Tool.Moneda(d.PrecioUnitario), Tool.Moneda(d.Subtotal));

            string unidades = pedido.TotalUnidades == 1 ? "1 unidad" : pedido.TotalUnidades + " unidades";
            lblTotal.Text = unidades + "  ·  " + Tool.Numero(pedido.PesoTotalKg) + " kg  ·  Total: " + Tool.Moneda(pedido.Total);
            btnQuitarItem.Enabled = pedido.Detalles.Count > 0;
            cboProducto_SelectedIndexChanged(null, EventArgs.Empty);
        }

        private void btnAgregarItem_Click(object sender, EventArgs e)
        {
            Producto producto = cboProducto.SelectedItem as Producto;
            if (producto == null)
                return;

            int cantidad = (int)numCantidad.Value;
            int disponible = DisponibleParaEstePedido(producto);
            if (cantidad > disponible)
            {
                errorProvider1.SetError(numCantidad, "Solo hay " + disponible + " unidades disponibles");
                return;
            }

            errorProvider1.SetError(numCantidad, "");
            errorProvider1.SetError(dgvItems, "");
            pedido.AgregarDetalle(producto, cantidad);
            numCantidad.Value = 1;
            RefrescarItems();
        }

        private void btnQuitarItem_Click(object sender, EventArgs e)
        {
            if (dgvItems.CurrentRow == null)
                return;

            pedido.Detalles.RemoveAt(dgvItems.CurrentRow.Index);
            RefrescarItems();
        }

        private bool Validar()
        {
            errorProvider1.Clear();
            bool ok = true;

            if (!Tool.EsTextoValido(txtCliente.Text))
            {
                errorProvider1.SetError(txtCliente, "Escriba el nombre del cliente");
                ok = false;
            }
            if (!Tool.EsNumero(txtTelefono.Text) || txtTelefono.Text.Length < 7)
            {
                errorProvider1.SetError(txtTelefono, "El teléfono debe tener solo números (mínimo 7)");
                ok = false;
            }
            if (!Tool.EsTextoValido(txtDireccion.Text))
            {
                errorProvider1.SetError(txtDireccion, "Escriba la dirección de entrega");
                ok = false;
            }
            if (!Tool.EsTextoValido(cboBarrio.Text))
            {
                errorProvider1.SetError(cboBarrio, "Escriba o elija el barrio");
                ok = false;
            }
            // La distancia es opcional (los pedidos recogidos en tienda no la necesitan),
            // pero si se escribe debe ser un numero positivo o cero
            double distancia;
            if (txtDistancia.Text.Trim() != "" && !Tool.LeerNumeroNoNegativo(txtDistancia.Text, out distancia))
            {
                errorProvider1.SetError(txtDistancia, "La distancia debe ser un número positivo o cero (o déjela vacía)");
                ok = false;
            }
            if (pedido.Detalles.Count == 0)
            {
                errorProvider1.SetError(dgvItems, "Agregue al menos un producto");
                ok = false;
            }
            return ok;
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (!Validar())
                return;

            pedido.Cliente = txtCliente.Text.Trim();
            pedido.Telefono = txtTelefono.Text.Trim();
            pedido.Direccion = txtDireccion.Text.Trim();
            pedido.Barrio = cboBarrio.Text.Trim();

            double distancia;
            if (Tool.LeerNumeroNoNegativo(txtDistancia.Text, out distancia))   // ya se valido en Validar()
                pedido.DistanciaKm = distancia;
            else
                pedido.DistanciaKm = null;     // sin distancia: se puede escribir al despachar a domicilio
            pedido.Urgente = chkUrgente.Checked;
            pedido.Fecha = DateTime.Now;

            try
            {
                repositorio.CrearPedido(pedido);      // valida stock, agrega y guarda el archivo
                PedidoCreado = pedido;
                DialogResult = DialogResult.OK;
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "No se pudo registrar el pedido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        ///
        /// Al salir de la direccion o del barrio: si esa direccion ya tuvo un pedido con
        /// distancia registrada, se propone la misma distancia (el usuario la puede cambiar).
        ///
        private void Direccion_Leave(object sender, EventArgs e)
        {
            if (txtDistancia.Text.Trim() != "" || txtDireccion.Text.Trim() == "" || cboBarrio.Text.Trim() == "")
                return;

            double? conocida = repositorio.DistanciaConocida(txtDireccion.Text, cboBarrio.Text);
            if (conocida.HasValue)
            {
                txtDistancia.Text = Tool.Numero(conocida.Value);
                lblNotaDistancia.Text = "Tomada de un pedido anterior";
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
        }
    }
}
