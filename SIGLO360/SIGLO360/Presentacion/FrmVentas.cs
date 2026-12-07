using System;
using System.Collections.Generic;
using System.Windows.Forms;
using SIGLO360.Domain;
using SIGLO360.Infraestructure;
using SIGLO360.Tools;

namespace SIGLO360.Presentacion
{
    ///
    /// HISTORIAL DE VENTAS: todas las facturas de venta que se han generado al despachar pedidos,
    /// de la mas reciente a la mas antigua. Se puede buscar por cliente o numero,
    /// y volver a abrir cualquier factura (doble clic o boton "Ver factura").
    /// Este formulario solo CONSULTA: las ventas se registran en RepositoryPedido.Despachar.
    ///
    public partial class FrmVentas : Form
    {
        private RepositoryVenta repositorio;

        public FrmVentas()
        {
            InitializeComponent();
        }

        private void FrmVentas_Load(object sender, EventArgs e)
        {
            repositorio = RepositoryVenta.GetInstance();

            Tool.EstilizarTabla(dgvVentas);
            colUnidades.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            colSubtotal.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            colEnvio.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            colTotal.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            colTotal.DefaultCellStyle.Font = new System.Drawing.Font(dgvVentas.Font, System.Drawing.FontStyle.Bold);

            Refrescar();
        }

        ///Al volver a esta ventana (por ejemplo despues de despachar) se actualiza la lista
        private void FrmVentas_Activated(object sender, EventArgs e)
        {
            if (repositorio != null)
                Refrescar();
        }

        ///Busca mientras se escribe (cliente, numero de factura o de pedido)
        private void txtBuscar_TextChanged(object sender, EventArgs e)
        {
            if (repositorio != null)
                Refrescar();
        }

        // 
        //  MOSTRAR
        // 

        ///Ventas que coinciden con el texto buscado (ya vienen ordenadas, la mas reciente primero)
        private List<Venta> VentasDelFiltro()
        {
            string buscado = txtBuscar.Text.Trim().ToLower();
            List<Venta> resultado = new List<Venta>();

            foreach (Venta v in repositorio.Historial())
            {
                bool coincide = buscado == "" ||
                                v.Id.ToLower().Contains(buscado) ||
                                v.PedidoId.ToLower().Contains(buscado) ||
                                v.Cliente.ToLower().Contains(buscado);

                if (coincide)
                    resultado.Add(v);
            }
            return resultado;
        }

        private void Refrescar()
        {
            Venta antes = VentaSeleccionada();
            List<Venta> ventas = VentasDelFiltro();

            // Tabla y total en un solo recorrido (acumulador)
            decimal totalVendido = 0;
            dgvVentas.Rows.Clear();
            foreach (Venta v in ventas)
            {
                int fila = dgvVentas.Rows.Add(v.Id, v.Fecha.ToString("dd/MM/yyyy h:mm tt", Configuracion.Cultura),
                                              v.PedidoId, v.Cliente, v.TextoModalidad, v.Unidades,
                                              Tool.Moneda(v.Subtotal), v.EsDomicilio ? Tool.Moneda(v.CostoEnvio) : "-",
                                              Tool.Moneda(v.Total), v.AtendidoPor);
                dgvVentas.Rows[fila].Tag = v;
                totalVendido = totalVendido + v.Total;
            }

            lblValorFacturas.Text = ventas.Count.ToString();
            lblValorTotal.Text = Tool.Moneda(totalVendido);

            if (ventas.Count == 0)
                lblConteo.Text = "No hay ventas para mostrar";
            else
                lblConteo.Text = ventas.Count + (ventas.Count == 1 ? " factura" : " facturas") +
                                 "  ·  doble clic en una fila para ver la factura";

            // Se vuelve a seleccionar la venta que estaba seleccionada (o la primera)
            bool marcada = false;
            foreach (DataGridViewRow r in dgvVentas.Rows)
            {
                r.Selected = antes != null && ((Venta)r.Tag).Id == antes.Id;
                if (r.Selected)
                    marcada = true;
            }
            if (!marcada && dgvVentas.Rows.Count > 0)
                dgvVentas.Rows[0].Selected = true;

            btnVerFactura.Enabled = ventas.Count > 0;
        }

        private Venta VentaSeleccionada()
        {
            if (dgvVentas.SelectedRows.Count == 0)
                return null;
            return dgvVentas.SelectedRows[0].Tag as Venta;
        }

        // 
        //  ACCIONES
        // 

        ///Abre la factura de la venta (con los mismos datos con que se emitio)
        private void VerFactura(Venta venta)
        {
            if (venta == null)
            {
                MessageBox.Show("Seleccione una factura de la lista.", "Historial de ventas",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            Pedido pedido = RepositoryPedido.GetInstance().GetById(venta.PedidoId);
            if (pedido == null)
            {
                MessageBox.Show("No se encontró el pedido " + venta.PedidoId + " de esta factura.", "Historial de ventas",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (FrmFactura ventana = new FrmFactura(pedido, venta))
            {
                ventana.ShowDialog(this);
            }
        }

        private void btnVerFactura_Click(object sender, EventArgs e)
        {
            VerFactura(VentaSeleccionada());
        }

        private void dgvVentas_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
                VerFactura(dgvVentas.Rows[e.RowIndex].Tag as Venta);
        }

        ///Boton "Cerrar" del encabezado
        private void btnCerrar_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
