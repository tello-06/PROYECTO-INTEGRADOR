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
    /// Pedidos del minimercado. Muestra la cola de despacho (urgentes primero) y permite
    /// crear, despachar, entregar y cancelar pedidos. Cada accion se guarda de inmediato.
    /// Al despachar se elige "En tienda" o "A domicilio" (FrmDespacho). Solo los domicilios
    /// tienen costo de envio, calculado con C(d,w) = c0 + c1*d + c2*d*w (Tools/CalculadoraDomicilio.cs).
    ///
    public partial class FrmPedidos : Form
    {
        private RepositoryPedido repositorio;
        private Pedido seleccionado;
        private CalculadoraDomicilio calculadora = new CalculadoraDomicilio();

        public FrmPedidos()
        {
            InitializeComponent();
        }

        private void FrmPedidos_Load(object sender, EventArgs e)
        {
            repositorio = RepositoryPedido.GetInstance();

            Tool.EstilizarTabla(dgvPedidos);
            Tool.EstilizarTabla(dgvItems);
            colTurno.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colUnidades.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            colPesoItem.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            colTotal.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            colCantidad.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            colPrecioItem.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            colSubtotal.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

            cboFiltro.SelectedIndex = 0;     // dispara Refrescar()
        }

        private void FrmPedidos_Activated(object sender, EventArgs e)
        {
            if (repositorio != null)
                Refrescar();
        }

        private void cboFiltro_SelectedIndexChanged(object sender, EventArgs e)
        {
            Refrescar();
        }

        // 
        //  MOSTRAR
        // 

        ///Pedidos que se deben mostrar segun el filtro elegido
        private List<Pedido> PedidosDelFiltro()
        {
            if (cboFiltro.SelectedIndex <= 0)
                return repositorio.ColaDeDespacho().ALista();   // ya vienen en orden de despacho

            List<Pedido> resultado = new List<Pedido>();
            foreach (Pedido p in repositorio.GetAll())
            {
                bool incluir = false;
                switch (cboFiltro.SelectedIndex)
                {
                    case 1: incluir = true; break;
                    case 2: incluir = p.Estado == EstadoPedido.Pendiente; break;
                    case 3: incluir = p.Estado == EstadoPedido.Despachado; break;
                    case 4: incluir = p.Estado == EstadoPedido.Entregado; break;
                    case 5: incluir = p.Estado == EstadoPedido.Cancelado; break;
                }
                if (incluir)
                    resultado.Add(p);
            }
            resultado.Sort((a, b) => b.Fecha.CompareTo(a.Fecha));     // el mas reciente primero
            return resultado;
        }

        private void Refrescar()
        {
            Cola<Pedido> cola = repositorio.ColaDeDespacho();
            List<Pedido> enCola = cola.ALista();

            dgvPedidos.Rows.Clear();
            foreach (Pedido p in PedidosDelFiltro())
            {
                int turno = enCola.IndexOf(p) + 1;      // 0 si no esta en la cola
                int fila = dgvPedidos.Rows.Add(turno > 0 ? turno.ToString() : "-", p.Id, p.TextoPrioridad,
                                               p.Fecha.ToString("dd/MM HH:mm"), p.Cliente, p.Barrio,
                                               TextoEntregaCorto(p),
                                               p.TotalUnidades, Tool.Moneda(p.Total), p.Estado.ToString());
                DataGridViewRow r = dgvPedidos.Rows[fila];
                r.Tag = p;

                if (p.Urgente)
                {
                    r.Cells[colPrioridad.Index].Style.ForeColor = Color.FromArgb(185, 28, 28);
                    r.Cells[colPrioridad.Index].Style.Font = new Font(dgvPedidos.Font, FontStyle.Bold);
                }
                r.Cells[colEstado.Index].Style.ForeColor = ColorDeEstado(p.Estado);
            }

            if (cola.EstaVacia)
                lblSiguiente.Text = "No hay pedidos en la cola";
            else
                lblSiguiente.Text = enCola.Count + " en cola  ·  Siguiente: " + cola.VerFrente().Id + " - " + cola.VerFrente().Cliente;

            // Se vuelve a seleccionar el pedido que estaba seleccionado (o el primero)
            Pedido aMostrar = null;
            foreach (DataGridViewRow r in dgvPedidos.Rows)
            {
                if (seleccionado != null && ((Pedido)r.Tag).Id == seleccionado.Id)
                    aMostrar = (Pedido)r.Tag;
            }
            if (aMostrar == null && dgvPedidos.Rows.Count > 0)
                aMostrar = (Pedido)dgvPedidos.Rows[0].Tag;

            MostrarDetalle(aMostrar);
        }

        private Color ColorDeEstado(EstadoPedido estado)
        {
            switch (estado)
            {
                case EstadoPedido.Pendiente: return Color.FromArgb(180, 83, 9);
                case EstadoPedido.Despachado: return Color.FromArgb(29, 78, 216);
                case EstadoPedido.Entregado: return Color.FromArgb(21, 128, 61);
                default: return Color.FromArgb(100, 116, 139);
            }
        }

        private void MostrarDetalle(Pedido p)
        {
            seleccionado = p;
            dgvItems.Rows.Clear();

            if (p == null)
            {
                lblPedido.Text = "Seleccione un pedido";
                lblCliente.Text = "";
                lblTelefono.Text = "";
                lblDireccion.Text = "";
                lblFecha.Text = "";
                lblEstado.Text = "";
                lblTotal.Text = "";
                btnDespachar.Enabled = false;
                btnEntregado.Enabled = false;
                btnCancelar.Enabled = false;
                MostrarEntrega(null);
                return;
            }

            int turno = repositorio.TurnoEnCola(p.Id);
            lblPedido.Text = p.Id + (p.Urgente ? "   (URGENTE)" : "");
            lblCliente.Text = "Cliente:  " + TextoClienteYDistancia(p);
            lblTelefono.Text = "Teléfono:  " + p.Telefono;
            lblDireccion.Text = "Dirección:  " + p.Direccion + ", " + p.Barrio;
            lblFecha.Text = "Fecha:  " + p.Fecha.ToString("dd/MM/yyyy hh:mm tt", Configuracion.Cultura);
            lblEstado.Text = "Estado:  " + p.Estado + (turno > 0 ? "  ·  turno " + turno + " en la cola" : "");
            lblEstado.ForeColor = ColorDeEstado(p.Estado);

            foreach (DetallePedido d in p.Detalles)
                dgvItems.Rows.Add(d.NombreProducto, d.Cantidad, Tool.Numero(d.PesoKg) + " kg",
                                  Tool.Moneda(d.PrecioUnitario), Tool.Moneda(d.Subtotal));

            lblTotal.Text = "Total de productos: " + Tool.Moneda(p.Total);
            MostrarEntrega(p);

            btnDespachar.Enabled = p.Estado == EstadoPedido.Pendiente;
            btnEntregado.Enabled = p.Estado == EstadoPedido.Despachado;
            btnCancelar.Enabled = p.Estado == EstadoPedido.Pendiente;

            foreach (DataGridViewRow r in dgvPedidos.Rows)
                r.Selected = r.Tag == p;
        }

        // 
        //  ENTREGA: EN TIENDA O A DOMICILIO
        // 

        ///Texto de la columna "Entrega" de la tabla
        private string TextoEntregaCorto(Pedido p)
        {
            if (p.Modalidad == ModalidadEntrega.EnTienda) return "Tienda";
            if (p.Modalidad == ModalidadEntrega.Domicilio) return "Domicilio";
            if (p.Estado == EstadoPedido.Cancelado) return "-";
            return "Por definir";
        }

        ///
        /// Ejemplo: "Tienda Don Pepe  -  4,5 km de distancia".
        /// En los pedidos recogidos en tienda no se muestra la distancia.
        ///
        private string TextoClienteYDistancia(Pedido p)
        {
            if (p.Modalidad == ModalidadEntrega.EnTienda)
                return p.Cliente + "  -  recogida en tienda";
            if (p.TieneDistancia)
                return p.Cliente + "  -  " + Tool.Numero(p.DistanciaKm.Value) + " km de distancia";
            return p.Cliente + "  -  distancia sin registrar";
        }

        ///
        /// Seccion "Entrega" del detalle:
        ///  - Recogida en tienda: sin distancia y sin costo de domicilio.
        ///  - A domicilio: distancia, peso, costo C(d,w) y derivadas parciales.
        ///  - Pendiente: todavia no se ha elegido; el costo se calcula al despachar a domicilio.
        ///
        private void MostrarEntrega(Pedido p)
        {
            lblDistancia.Text = "-";
            lblPeso.Text = "-";
            lblCostoDomicilio.Text = "-";
            lblPorKm.Text = "-";
            lblPorKg.Text = "-";
            lblNotaEntrega.Text = "";
            lblModalidad.Text = "";

            if (p == null)
                return;

            double w = p.PesoTotalKg;      // peso total del pedido (kg)
            lblPeso.Text = Tool.Numero(w) + " kg";
            lblModalidad.Text = p.TextoModalidad;

            if (p.Modalidad == ModalidadEntrega.EnTienda)
            {
                lblModalidad.ForeColor = Color.FromArgb(21, 128, 61);
                lblDistancia.Text = "No aplica";
                lblCostoDomicilio.Text = "No aplica";
                lblNotaEntrega.Text = "El pedido es recogido por el cliente en el minimercado.";
                return;
            }

            lblDistancia.Text = p.TieneDistancia ? Tool.Numero(p.DistanciaKm.Value) + " km" : "Sin registrar";

            if (p.Modalidad == ModalidadEntrega.PorDefinir)
            {
                lblModalidad.ForeColor = Color.FromArgb(100, 116, 139);
                if (p.Estado == EstadoPedido.Pendiente)
                    lblNotaEntrega.Text = "La modalidad de entrega se elige al despachar el pedido.";
                return;
            }

            // ---- A domicilio: se aplica el modelo C(d,w) = c0 + c1*d + c2*d*w ----
            lblModalidad.ForeColor = Color.FromArgb(29, 78, 216);

            // ∂C/∂d = c1 + c2*w  -> cuanto sube el costo por cada km adicional
            lblPorKm.Text = Tool.Moneda((decimal)calculadora.DerivadaDistancia(w)) + " por km";

            if (!p.TieneDistancia)
            {
                lblCostoDomicilio.Text = "Falta la distancia";
                lblNotaEntrega.Text = "Pedido de una versión anterior sin distancia registrada.";
                return;
            }

            double d = p.DistanciaKm.Value;  // distancia del domicilio (km)
            lblCostoDomicilio.Text = Tool.Moneda((decimal)calculadora.Costo(d, w));        // C(d,w)
            lblPorKg.Text = Tool.Moneda((decimal)calculadora.DerivadaPeso(d)) + " por kg";  // ∂C/∂w = c2*d
        }

        private void dgvPedidos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
                MostrarDetalle(dgvPedidos.Rows[e.RowIndex].Tag as Pedido);
        }

        private void Mensaje(string texto)
        {
            FrmPrincipal principal = MdiParent as FrmPrincipal;
            if (principal != null)
            {
                principal.MostrarMensaje(texto);
                principal.ActualizarResumen();
            }
        }

        // 
        //  ACCIONES
        // 

        private void btnNuevoPedido_Click(object sender, EventArgs e)
        {
            using (FrmNuevoPedido ventana = new FrmNuevoPedido())
            {
                if (ventana.ShowDialog(this) == DialogResult.OK)
                {
                    seleccionado = ventana.PedidoCreado;
                    Refrescar();
                    Mensaje("Pedido " + seleccionado.Id + " registrado. Turno en la cola: " + repositorio.TurnoEnCola(seleccionado.Id));
                }
            }
        }

        ///Abre la ventana para elegir "En tienda" o "A domicilio" y despachar el pedido seleccionado
        private void btnDespachar_Click(object sender, EventArgs e)
        {
            if (seleccionado == null || seleccionado.Estado != EstadoPedido.Pendiente)
                return;

            Pedido pedido = seleccionado;
            using (FrmDespacho ventana = new FrmDespacho(pedido))
            {
                if (ventana.ShowDialog(this) != DialogResult.OK)
                    return;
            }

            seleccionado = pedido;
            Refrescar();
            MostrarDetalle(pedido);     // se ve el pedido despachado aunque ya no este en la cola

            // Mensaje en la barra de estado segun la modalidad elegida
            if (pedido.EsDomicilio)
            {
                double costo = calculadora.Costo(pedido.DistanciaKm.Value, pedido.PesoTotalKg);
                Mensaje("Pedido " + pedido.Id + " enviado a domicilio  ·  " + pedido.Cliente + "  ·  " +
                        Tool.Numero(pedido.DistanciaKm.Value) + " km  ·  envío " + Tool.Moneda((decimal)costo));
            }
            else
            {
                Mensaje("Pedido " + pedido.Id + " listo para ser recogido en el minimercado  ·  " + pedido.Cliente);
            }

            // En lugar del mensaje simple se muestra la FACTURA DE VENTA
            using (FrmFactura factura = new FrmFactura(pedido))
            {
                factura.ShowDialog(this);
            }
        }

        private void btnEntregado_Click(object sender, EventArgs e)
        {
            if (seleccionado == null)
                return;

            try
            {
                repositorio.MarcarEntregado(seleccionado.Id);
                Refrescar();
                Mensaje("Pedido " + seleccionado.Id + " entregado");
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "Pedidos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            if (seleccionado == null)
                return;

            DialogResult respuesta = MessageBox.Show("¿Cancelar el pedido " + seleccionado.Id + " de " + seleccionado.Cliente + "?",
                                                     "Cancelar pedido", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (respuesta != DialogResult.Yes)
                return;

            try
            {
                repositorio.Cancelar(seleccionado.Id);
                Refrescar();
                Mensaje("Pedido " + seleccionado.Id + " cancelado. Las unidades apartadas quedan libres.");
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "Pedidos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        ///Boton "Cerrar" del encabezado
        private void btnCerrar_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
