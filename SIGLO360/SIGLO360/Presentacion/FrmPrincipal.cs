using System;
using System.Drawing;
using System.Windows.Forms;
using SIGLO360.Domain;
using SIGLO360.Infraestructure;
using SIGLO360.Tools;

namespace SIGLO360.Presentacion
{
    // Ventana principal (contenedor MDI). Desde aqui se abren los demas formularios.
    // Se abre despues de iniciar sesion en FrmLogin y muestra de una vez la seccion
    // Productos (ya no hay pantalla de bienvenida).
    public partial class FrmPrincipal : Form
    {
        public FrmPrincipal()
        {
            InitializeComponent();
        }

        private void FrmPrincipal_Load(object sender, EventArgs e)
        {
            lblFecha.Text = "Usuario: " + Sesion.Usuario + "   ·   " +
                            DateTime.Now.ToString("dddd d 'de' MMMM yyyy", Configuracion.Cultura);

            // El area gris del contenedor MDI es un control MdiClient: solo se le cambia el color.
            // (Antes aqui se dibujaba una pantalla de bienvenida; se quito para entrar directo a trabajar.)
            foreach (Control control in Controls)
            {
                MdiClient area = control as MdiClient;
                if (area != null)
                    area.BackColor = Color.FromArgb(232, 236, 243);
            }

            // Los lotes se cargan al iniciar: asi cada producto muestra la fecha de su lote
            // que vence primero (y, si vienen datos de la version 12, se crean sus lotes).
            RepositoryLote.GetInstance();

            ActualizarResumen();
        }

        // Se ejecuta cuando la ventana principal ya esta visible en pantalla. En ese momento
        // se abre la seccion Productos, asi el usuario entra directo a trabajar despues del login.
        // (Se hace aqui y no en Load para que el formulario hijo tome el tamaño final de la ventana.)
        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            AbrirFormulario(new FrmProducto());
        }

        // Abre un formulario hijo dentro de la ventana principal. Se muestra sin borde y
        // ocupando todo el espacio (Dock = Fill); cada uno tiene su propio boton "Cerrar".
        // Si ya habia uno del mismo tipo abierto, se trae al frente en vez de abrir otro.
        private void AbrirFormulario(Form nuevo)
        {
            foreach (Form hijo in MdiChildren)
            {
                if (hijo.GetType() == nuevo.GetType())
                {
                    nuevo.Dispose();
                    hijo.BringToFront();
                    hijo.Activate();
                    return;
                }
            }

            nuevo.MdiParent = this;
            nuevo.FormBorderStyle = FormBorderStyle.None;
            nuevo.Dock = DockStyle.Fill;
            nuevo.Show();
        }

        // Cada vez que cambia la ventana activa se marca su boton en la barra,
        // asi el usuario sabe en que seccion esta
        private void FrmPrincipal_MdiChildActivate(object sender, EventArgs e)
        {
            Form activa = ActiveMdiChild;
            tsbProductos.Checked = activa is FrmProducto;
            tsbInventario.Checked = activa is FrmInventario;
            tsbEstanterias.Checked = activa is FrmEstanteria;
            tsbPedidos.Checked = activa is FrmPedidos;
            tsbVentas.Checked = activa is FrmVentas;
        }

        // Los formularios hijos usan este metodo para mostrar mensajes abajo
        public void MostrarMensaje(string mensaje)
        {
            Tool.MostrarMensajeBarraEstado(lblEstado, progresoEstado, mensaje);
        }

        // Resumen de la barra de estado. Los hijos lo llaman despues de guardar
        public void ActualizarResumen()
        {
            RepositoryProducto productos = RepositoryProducto.GetInstance();
            RepositoryPedido pedidos = RepositoryPedido.GetInstance();

            int stockBajo = ConsultaInventario.ContarStockBajo();         
            int porVencer = ConsultaInventario.ContarVencidosOPorVencer();
            int enCola = pedidos.ColaDeDespacho().Cantidad;

            lblResumen.Text = "Productos: " + productos.Count + "   ·   Stock bajo: " + stockBajo +
                              "   ·   Vencidos o por vencer: " + porVencer +
                              "   ·   Pedidos en cola: " + enCola;
        }


        private void tsbProductos_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new FrmProducto());
        }

        private void tsbInventario_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new FrmInventario());
        }

        private void tsbEstanterias_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new FrmEstanteria());
        }

        private void tsbPedidos_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new FrmPedidos());
        }

        private void tsbVentas_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new FrmVentas());
        }

        private void tsbSalir_Click(object sender, EventArgs e)
        {
            Close();     
        }
    }
}
