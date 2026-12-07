using System;
using System.Windows.Forms;
using SIGLO360.Domain;
using SIGLO360.Infraestructure;
using SIGLO360.Tools;

namespace SIGLO360.Presentacion
{
    ///
    /// Ventana de dialogo para despachar un pedido. Pregunta como se entrega:
    ///  - En tienda:   el cliente lo recoge. No se usa la distancia ni el modelo de costos.
    ///  - A domicilio: se muestran cliente, direccion, barrio, distancia y peso, y se calcula
    ///                 el costo con C(d,w) = c0 + c1*d + c2*d*w (Tools/CalculadoraDomicilio.cs).
    /// Si todo sale bien devuelve DialogResult.OK.
    ///
    public partial class FrmDespacho : Form
    {
        private RepositoryPedido repositorio;
        private Pedido pedido;
        private CalculadoraDomicilio calculadora = new CalculadoraDomicilio();

        public FrmDespacho(Pedido pedidoADespachar)
        {
            InitializeComponent();
            pedido = pedidoADespachar;
        }

        private void FrmDespacho_Load(object sender, EventArgs e)
        {
            repositorio = RepositoryPedido.GetInstance();
            lblTitulo.Text = "Despachar pedido " + pedido.Id;

            // Al abrir no hay ninguna opcion elegida: el usuario debe escoger una
            pnlTienda.Visible = false;
            pnlDomicilio.Visible = false;
            lblElija.Visible = true;

            // ---- Datos para "En tienda" ----
            string unidades = pedido.TotalUnidades == 1 ? "1 unidad" : pedido.TotalUnidades + " unidades";
            lblInfoTienda.Text = "Cliente:  " + pedido.Cliente + "\n" +
                                 "Teléfono:  " + pedido.Telefono + "\n" +
                                 "Pedido:  " + unidades + "  ·  " + Tool.Moneda(pedido.Total) + "\n\n" +
                                 "El pedido será recogido por el cliente en el minimercado.\n" +
                                 "Al despacharlo quedará listo para su entrega en el punto de venta.";

            // ---- Datos para "A domicilio" ----
            lblClienteDom.Text = "Cliente:  " + pedido.Cliente + "   ·   Teléfono: " + pedido.Telefono;
            lblDireccionDom.Text = "Dirección:  " + pedido.Direccion;
            lblBarrioDom.Text = "Barrio:  " + pedido.Barrio;

            if (pedido.TieneDistancia)
            {
                txtDistancia.Text = Tool.Numero(pedido.DistanciaKm.Value);
                lblNotaDistancia.Text = "Distancia registrada en el pedido";
            }
            else
            {
                txtDistancia.Text = "";
                lblNotaDistancia.Text = "Ingrese la distancia para calcular el costo del envío";
            }
        }

        // 
        //  ELEGIR LA MODALIDAD
        // 

        private void Modalidad_CheckedChanged(object sender, EventArgs e)
        {
            lblElija.Visible = !rdbTienda.Checked && !rdbDomicilio.Checked;
            pnlTienda.Visible = rdbTienda.Checked;
            pnlDomicilio.Visible = rdbDomicilio.Checked;
            btnDespachar.Enabled = rdbTienda.Checked || rdbDomicilio.Checked;
            errorProvider1.Clear();

            if (rdbDomicilio.Checked)
            {
                CalcularDomicilio();
                txtDistancia.Focus();
            }
        }

        ///
        /// Aplica el modelo de costos (solo para "A domicilio"):
        ///   C(d,w) = c0 + c1*d + c2*d*w,   ∂C/∂d = c1 + c2*w,   ∂C/∂w = c2*d
        /// d = distancia escrita (km), w = peso total del pedido (kg).
        ///
        private void CalcularDomicilio()
        {
            double w = pedido.PesoTotalKg;
            lblPeso.Text = Tool.Numero(w) + " kg";
            lblPorKm.Text = Tool.Moneda((decimal)calculadora.DerivadaDistancia(w)) + " por km";

            double d;
            if (!Tool.LeerNumeroNoNegativo(txtDistancia.Text, out d))
            {
                lblCostoDomicilio.Text = "Pendiente de la distancia";
                lblPorKg.Text = "Pendiente de la distancia";
                return;
            }

            lblCostoDomicilio.Text = Tool.Moneda((decimal)calculadora.Costo(d, w));
            lblPorKg.Text = Tool.Moneda((decimal)calculadora.DerivadaPeso(d)) + " por kg";
        }

        private void txtDistancia_TextChanged(object sender, EventArgs e)
        {
            if (rdbDomicilio.Checked)
                CalcularDomicilio();     // el costo cambia mientras se escribe la distancia
        }

        // 
        //  DESPACHAR
        // 

        private void btnDespachar_Click(object sender, EventArgs e)
        {
            errorProvider1.Clear();

            try
            {
                if (rdbTienda.Checked)
                {
                    repositorio.Despachar(pedido.Id, ModalidadEntrega.EnTienda);
                }
                else if (rdbDomicilio.Checked)
                {
                    double distancia;
                    if (!Tool.LeerNumeroNoNegativo(txtDistancia.Text, out distancia))
                    {
                        errorProvider1.SetError(txtDistancia, "Ingrese la distancia en km (número positivo o cero)");
                        return;
                    }

                    // Los domicilios se atienden en el orden de la cola; se avisa si se adelanta uno
                    int turno = repositorio.TurnoEnCola(pedido.Id);
                    if (turno > 1)
                    {
                        DialogResult respuesta = MessageBox.Show("El pedido " + pedido.Id + " ocupa el turno " + turno +
                                                                 " en la cola de despacho.\n\n¿Desea enviarlo antes que los pedidos anteriores?",
                                                                 "Confirmar envío", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                        if (respuesta != DialogResult.Yes)
                            return;
                    }

                    if (!pedido.TieneDistancia || pedido.DistanciaKm.Value != distancia)
                        repositorio.RegistrarDistancia(pedido.Id, distancia);

                    repositorio.Despachar(pedido.Id, ModalidadEntrega.Domicilio);
                }
                else
                {
                    return;
                }

                DialogResult = DialogResult.OK;
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "No se pudo despachar", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
        }
    }
}
