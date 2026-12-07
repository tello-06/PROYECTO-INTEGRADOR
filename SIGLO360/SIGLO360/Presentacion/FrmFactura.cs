using System;
using System.Drawing;
using System.Windows.Forms;
using SIGLO360.Domain;
using SIGLO360.Infraestructure;
using SIGLO360.Tools;

namespace SIGLO360.Presentacion
{
    ///
    /// Muestra la FACTURA DE VENTA de un pedido recien despachado (reemplaza el mensaje
    /// simple que salia antes). La factura se dibuja en un panel blanco que simula la hoja;
    /// el dibujo lo hace la clase Tools/Factura.cs.
    /// Tambien se abre desde el Historial de ventas (FrmVentas) para volver a ver una factura.
    ///
    public partial class FrmFactura : Form
    {
        private const int MargenHoja = 40;     // margen blanco alrededor de la factura (pixeles)

        private Factura factura;
        private bool desdeHistorial;     // true si se abrio desde el Historial de ventas

        ///Factura de un pedido recien despachado (la que ya quedo guardada en el historial)
        public FrmFactura(Pedido pedidoDespachado)
        {
            InitializeComponent();
            Venta venta = RepositoryVenta.GetInstance().BuscarPorPedido(pedidoDespachado.Id);
            factura = venta != null ? new Factura(pedidoDespachado, venta) : new Factura(pedidoDespachado);
        }

        ///Factura de una venta del historial
        public FrmFactura(Pedido pedido, Venta venta)
        {
            InitializeComponent();
            factura = new Factura(pedido, venta);
            desdeHistorial = true;
        }

        private void FrmFactura_Load(object sender, EventArgs e)
        {
            Pedido pedido = factura.Pedido;
            Text = "Factura " + factura.Numero;

            // Franja de arriba: desde el historial dice cuando fue la venta;
            // al despachar confirma el envio o la recogida (lo que antes decia el mensaje)
            if (desdeHistorial)
            {
                pnlAviso.BackColor = Color.FromArgb(31, 42, 68);
                lblAvisoDetalle.ForeColor = Color.FromArgb(169, 180, 207);
                picAviso.Image = Properties.Resources.ventas32;
                lblAviso.Text = "Factura " + factura.Numero + "  ·  venta del " +
                                factura.FechaEmision.ToString("dd/MM/yyyy h:mm tt", Configuracion.Cultura);
                lblAvisoDetalle.Text = pedido.Cliente + "  ·  " + pedido.TextoModalidad +
                                       "  ·  total " + Tool.Moneda(factura.TotalAPagar);
            }
            else if (pedido.EsDomicilio)
            {
                lblAviso.Text = "Pedido " + pedido.Id + " enviado a domicilio";
                lblAvisoDetalle.Text = pedido.Cliente + "  ·  " + pedido.Direccion + ", " + pedido.Barrio +
                                       "  ·  " + Tool.Numero(pedido.DistanciaKm ?? 0) + " km";
            }
            else
            {
                lblAviso.Text = "Pedido " + pedido.Id + " listo para ser recogido en el minimercado";
                lblAvisoDetalle.Text = pedido.Cliente + "  ·  Teléfono " + pedido.Telefono;
            }

            AjustarAltoHoja();
        }

        ///
        /// Calcula cuanto mide la factura (depende de cuantos productos tenga el pedido)
        /// y le da ese alto al panel blanco. Si no cabe en la ventana aparece la barra de desplazamiento.
        ///
        private void AjustarAltoHoja()
        {
            float alto;
            using (Graphics g = pnlHoja.CreateGraphics())
            {
                RectangleF area = new RectangleF(MargenHoja, MargenHoja, pnlHoja.Width - 2 * MargenHoja, 10000);
                alto = factura.Dibujar(g, area);
            }
            pnlHoja.Height = (int)Math.Ceiling(alto) + 2 * MargenHoja;
            CentrarHoja();
            pnlHoja.Invalidate();
        }

        private void CentrarHoja()
        {
            int x = Math.Max(16, (pnlFondo.ClientSize.Width - pnlHoja.Width) / 2);
            pnlHoja.Left = x + pnlFondo.AutoScrollPosition.X;
        }

        private void pnlFondo_Resize(object sender, EventArgs e)
        {
            CentrarHoja();
        }

        private void pnlHoja_Paint(object sender, PaintEventArgs e)
        {
            // Borde gris suave de la "hoja"
            using (Pen borde = new Pen(Color.FromArgb(203, 213, 225)))
                e.Graphics.DrawRectangle(borde, 0, 0, pnlHoja.Width - 1, pnlHoja.Height - 1);

            RectangleF area = new RectangleF(MargenHoja, MargenHoja,
                                             pnlHoja.Width - 2 * MargenHoja, pnlHoja.Height - 2 * MargenHoja);
            factura.Dibujar(e.Graphics, area);
        }
    }
}
