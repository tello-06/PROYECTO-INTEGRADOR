using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using SIGLO360.Domain;
using SIGLO360.Infraestructure;
using SIGLO360.Tools;

namespace SIGLO360.Presentacion
{
    ///
    /// INVENTARIO (version 14). Separa el inventario del catalogo de productos:
    ///  - Productos (FrmProducto) dice QUE se vende: nombre, precio, medidas...
    ///  - Inventario (esta ventana) dice CUANTO hay y cuanto se puede VENDER:
    ///      stock fisico - apartado en pedidos - vencido = disponible.
    /// Aqui tambien se manejan los lotes: la entrada de mercancia (lote nuevo con su fecha)
    /// y la baja de un lote. Cada entrada o baja se guarda de inmediato en lotes.txt (Commit).
    ///
    public partial class FrmInventario : Form
    {
        private RepositoryProducto productos;
        private RepositoryLote lotes;
        private bool cargando = false;      // evita reaccionar a SelectionChanged mientras se llena la tabla

        private static readonly Color Rojo = Color.FromArgb(185, 28, 28);
        private static readonly Color Ambar = Color.FromArgb(180, 83, 9);
        private static readonly Color Verde = Color.FromArgb(21, 128, 61);
        private static readonly Color Gris = Color.FromArgb(100, 116, 139);

        public FrmInventario()
        {
            InitializeComponent();
        }

        private void FrmInventario_Load(object sender, EventArgs e)
        {
            productos = RepositoryProducto.GetInstance();
            lotes = RepositoryLote.GetInstance();

            Tool.EstilizarTabla(dgvInventario);
            Tool.EstilizarTabla(dgvLotes);
            foreach (DataGridViewColumn c in new DataGridViewColumn[] { colFisico, colApartado, colVencido, colDisponible, colMinimo, colUnidadesLote })
                c.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            foreach (DataGridViewColumn c in new DataGridViewColumn[] { colProximo, colVenceLote, colIngresoLote })
                c.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colDisponible.DefaultCellStyle.Font = new Font(dgvInventario.Font, FontStyle.Bold);

            dtpVenceEntrada.Value = DateTime.Today.AddDays(30);
            cboMostrar.SelectedIndex = 0;      // dispara Refrescar()
        }

        ///Al volver a esta ventana (despues de despachar o de cambiar el catalogo) se actualiza
        private void FrmInventario_Activated(object sender, EventArgs e)
        {
            if (productos != null)
                Refrescar();
        }

        private void cboMostrar_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (productos != null)
                Refrescar();
        }

        private void txtBuscar_TextChanged(object sender, EventArgs e)
        {
            if (productos != null)
                Refrescar();
        }

        // 
        //  TABLA DE EXISTENCIAS
        // 

        ///Filtro "Mostrar" + busqueda por codigo o nombre
        private bool PasaFiltro(Existencia ex)
        {
            string buscado = txtBuscar.Text.Trim().ToLower();
            if (buscado != "" && !ex.Producto.Id.ToLower().Contains(buscado) && !ex.Producto.Nombre.ToLower().Contains(buscado))
                return false;

            switch (cboMostrar.SelectedIndex)
            {
                case 1: return ex.Disponible > 0;                      // Disponibles para vender
                case 2: return ex.StockBajo;                           // Stock bajo
                case 3: return ex.Disponible == 0;                     // Agotados o sin disponible
                case 4: return ex.AlertaVencimiento;                   // Vencidos o por vencer
                default: return true;                                  // Todos
            }
        }

        private void Refrescar()
        {
            string antes = ProductoSeleccionado() != null ? ProductoSeleccionado().Id : null;
            List<Existencia> todas = ConsultaInventario.Todas();

            // Tarjetas: siempre de TODO el inventario (acumuladores en un solo recorrido)
            int enBodega = 0, disponibles = 0, conAlerta = 0;
            decimal valor = 0;
            foreach (Existencia ex in todas)
            {
                enBodega = enBodega + ex.StockFisico;
                disponibles = disponibles + ex.Disponible;
                valor = valor + ex.ValorInventario;
                if (ex.StockBajo || ex.AlertaVencimiento || ex.Disponible == 0)
                    conAlerta++;
            }
            lblValorBodega.Text = enBodega.ToString("N0", Configuracion.Cultura);
            lblValorDisponibles.Text = disponibles.ToString("N0", Configuracion.Cultura);
            lblValorInventario.Text = Tool.Moneda(valor);
            lblValorAlertas.Text = conAlerta.ToString();

            // Tabla: solo lo que pasa el filtro
            cargando = true;
            dgvInventario.Rows.Clear();
            foreach (Existencia ex in todas)
            {
                if (!PasaFiltro(ex))
                    continue;

                Producto p = ex.Producto;
                string vence = ex.ProximoVencimiento.HasValue ? ex.ProximoVencimiento.Value.ToString("dd/MM/yyyy") : "—";
                int fila = dgvInventario.Rows.Add(p.Id, p.Nombre, p.Zona, ex.StockFisico, ex.Apartado, ex.Vencido,
                                                  ex.Disponible, p.StockMinimo, vence, ex.Estado);
                DataGridViewRow r = dgvInventario.Rows[fila];
                r.Tag = ex;

                Pintar(r.Cells[colDisponible.Index], ex.Disponible == 0 ? Rojo : Verde, true);
                if (ex.Vencido > 0)
                    Pintar(r.Cells[colVencido.Index], Rojo, true);
                if (ex.Apartado > 0)
                    Pintar(r.Cells[colApartado.Index], Ambar, false);
                Pintar(r.Cells[colProximo.Index], ColorDeVencimiento(ex.ProximoVencimiento.HasValue, ex.EstaVencido, ex.PorVencer),
                       ex.AlertaVencimiento);
                r.Cells[colProximo.Index].ToolTipText = ex.TextoVencimiento;
                Color colorEstado = ex.Estado == "Disponible" ? Verde : (ex.Estado == "Stock bajo" ? Ambar : Rojo);
                Pintar(r.Cells[colEstado.Index], colorEstado, true);
            }

            // Se vuelve a seleccionar el producto que estaba seleccionado (o el primero)
            bool marcado = false;
            foreach (DataGridViewRow r in dgvInventario.Rows)
            {
                if (antes != null && ((Existencia)r.Tag).Producto.Id == antes)
                {
                    r.Selected = true;
                    dgvInventario.CurrentCell = r.Cells[0];
                    marcado = true;
                    break;
                }
            }
            if (!marcado && dgvInventario.Rows.Count > 0)
            {
                dgvInventario.Rows[0].Selected = true;
                dgvInventario.CurrentCell = dgvInventario.Rows[0].Cells[0];
            }
            cargando = false;

            lblConteo.Text = dgvInventario.Rows.Count + " de " + todas.Count + " productos";
            MostrarSeleccion();
        }

        private static void Pintar(DataGridViewCell celda, Color color, bool negrita)
        {
            celda.Style.ForeColor = color;
            celda.Style.SelectionForeColor = color;
            if (negrita)
                celda.Style.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
        }

        private static Color ColorDeVencimiento(bool tieneFecha, bool vencido, bool porVencer)
        {
            if (!tieneFecha) return Gris;
            if (vencido) return Rojo;
            if (porVencer) return Ambar;
            return Verde;
        }

        private Producto ProductoSeleccionado()
        {
            if (dgvInventario.CurrentRow == null)
                return null;
            Existencia ex = dgvInventario.CurrentRow.Tag as Existencia;
            return ex != null ? ex.Producto : null;
        }

        private void dgvInventario_SelectionChanged(object sender, EventArgs e)
        {
            // Al cerrar la ventana la tabla tambien cambia su seleccion mientras se destruye:
            // en ese momento ya no se debe tocar la tabla de lotes.
            if (!cargando && !IsDisposed && !Disposing && Visible)
                MostrarSeleccion();
        }

        // 
        //  LOTES DEL PRODUCTO SELECCIONADO
        // 

        private void MostrarSeleccion()
        {
            Producto p = ProductoSeleccionado();
            dgvLotes.Rows.Clear();
            errorProvider1.Clear();

            if (p == null)
            {
                lblSeccionLotes.Text = "Lotes";
                lblProductoEntrada.Text = "Seleccione un producto en la tabla";
                btnIngresar.Enabled = false;
                btnBajaLote.Enabled = false;
                return;
            }

            List<Lote> suyos = lotes.LotesDe(p.Id);
            foreach (Lote l in suyos)
            {
                string vence = l.FechaVencimiento.HasValue ? l.FechaVencimiento.Value.ToString("dd/MM/yyyy") : "—";
                int fila = dgvLotes.Rows.Add(l.Id, l.Cantidad, vence, l.TextoVencimiento, l.FechaIngreso.ToString("dd/MM/yyyy"));
                dgvLotes.Rows[fila].Tag = l;
                Color color = ColorDeVencimiento(l.FechaVencimiento.HasValue, l.EstaVencido, l.PorVencer);
                Pintar(dgvLotes.Rows[fila].Cells[colVenceLote.Index], color, l.EstaVencido || l.PorVencer);
                Pintar(dgvLotes.Rows[fila].Cells[colEstadoLote.Index], color, l.EstaVencido || l.PorVencer);
            }

            lblSeccionLotes.Text = "Lotes de " + p.Nombre + "  (" + suyos.Count + ")";
            lblProductoEntrada.Text = "Para: " + p.Id + " - " + p.Nombre;
            btnIngresar.Enabled = true;
            btnBajaLote.Enabled = suyos.Count > 0;
        }

        ///Entrada de mercancia: crea un LOTE NUEVO con su fecha y suma sus unidades al stock
        private void btnIngresar_Click(object sender, EventArgs e)
        {
            Producto p = ProductoSeleccionado();
            if (p == null)
                return;

            errorProvider1.Clear();
            if (numEntrada.Value <= 0)
            {
                errorProvider1.SetError(numEntrada, "Escriba cuántas unidades llegaron");
                return;
            }
            DateTime? vence = dtpVenceEntrada.Checked ? dtpVenceEntrada.Value.Date : (DateTime?)null;
            if (vence.HasValue && vence.Value < DateTime.Today)
            {
                errorProvider1.SetError(dtpVenceEntrada, "Esa fecha ya pasó: no se puede ingresar mercancía vencida");
                return;
            }

            int antes = lotes.StockDe(p.Id);
            try
            {
                Lote lote = lotes.RegistrarEntrada(p, (int)numEntrada.Value, vence);
                Guardar();
                Mensaje("Lote " + lote.Id + ": entraron " + lote.Cantidad + " unidades de " + p.Nombre +
                        (vence.HasValue ? " que vencen el " + vence.Value.ToString("dd/MM/yyyy") : " (sin vencimiento)") +
                        ". En bodega: " + antes + " → " + lotes.StockDe(p.Id));
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "No se pudo ingresar", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            numEntrada.Value = 0;
            Refrescar();
        }

        ///Retira el lote seleccionado (por ejemplo, vencido o dañado) y descuenta sus unidades
        private void btnBajaLote_Click(object sender, EventArgs e)
        {
            Producto p = ProductoSeleccionado();
            if (p == null || dgvLotes.CurrentRow == null)
                return;
            Lote lote = dgvLotes.CurrentRow.Tag as Lote;
            if (lote == null)
                return;

            DialogResult respuesta = MessageBox.Show("¿Dar de baja el lote " + lote.Id + " de " + p.Nombre + "?\n\n" +
                                                     lote.Cantidad + " unidades  ·  " + lote.TextoVencimiento + "\n\n" +
                                                     "Estas unidades se descuentan del inventario.",
                                                     "Dar de baja lote", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (respuesta != DialogResult.Yes)
                return;

            try
            {
                int retiradas = lotes.DarDeBaja(p, lote.Id);
                Guardar();
                Mensaje("Lote " + lote.Id + " dado de baja: se retiraron " + retiradas + " unidades de " + p.Nombre);
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "No se pudo dar de baja", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            Refrescar();
        }

        ///Unit of Work: las entradas y bajas cambian solo los lotes (lotes.txt)
        private void Guardar()
        {
            lotes.Commit();
            FrmPrincipal principal = MdiParent as FrmPrincipal;
            if (principal != null)
                principal.ActualizarResumen();
        }

        private void Mensaje(string texto)
        {
            FrmPrincipal principal = MdiParent as FrmPrincipal;
            if (principal != null)
                principal.MostrarMensaje(texto);
        }

        ///Boton "Cerrar" del encabezado
        private void btnCerrar_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
