using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using SIGLO360.Domain;

namespace SIGLO360.Tools
{
    /// FACTURA DE VENTA de un pedido despachado.
    ///
    /// Guarda los datos de la factura  y sabe
    /// DIBUJARSE con GDI+ (clase Graphics) en el panel blanco de FrmFactura (evento Paint).
    ///
    /// Las posiciones se calculan como proporciones del ancho disponible y los tamaños de
    /// letra estan en puntos, por eso la factura se ve bien aunque cambie el tamaño de la ventana.
    public class Factura
    {
        private static readonly Color AzulOscuro = Color.FromArgb(31, 42, 68);
        private static readonly Color TextoNormal = Color.FromArgb(30, 41, 59);
        private static readonly Color TextoSuave = Color.FromArgb(100, 116, 139);
        private static readonly Color Linea = Color.FromArgb(203, 213, 225);
        private static readonly Color FondoSuave = Color.FromArgb(241, 245, 249);
        private static readonly Color FilaAlterna = Color.FromArgb(248, 250, 252);
        private static readonly Color Verde = Color.FromArgb(21, 128, 61);

        public Pedido Pedido { get; private set; }

        ///Numero de la factura, FV- seguido del codigo del pedido (FV-PD0005)
        public string Numero { get; private set; }

        public DateTime FechaEmision { get; private set; }

        ///Costo del domicilio con C(d,w), redondeado a pesos. 0 si se recoge en tienda
        public decimal CostoEnvio { get; private set; }

        public string AtendidoPor { get; private set; }

        public decimal SubtotalProductos
        {
            get { return Pedido.Total; }
        }

        public decimal TotalAPagar
        {
            get { return SubtotalProductos + CostoEnvio; }
        }

        ///Factura nueva: se emite ahora y la atiende el usuario que inicio sesion
        public Factura(Pedido pedido)
            : this(pedido, DateTime.Now, string.IsNullOrEmpty(Sesion.Usuario) ? "-" : Sesion.Usuario)
        {
        }

        ///Factura con una fecha y un usuario dados (la usa el historial para pedidos antiguos)
        public Factura(Pedido pedido, DateTime fechaEmision, string atendidoPor)
        {
            if (pedido == null)
                throw new ArgumentNullException("pedido");

            Pedido = pedido;
            Numero = "FV-" + pedido.Id;
            FechaEmision = fechaEmision;
            AtendidoPor = atendidoPor;

            // Solo los pedidos a domicilio pagan envio: C(d,w) = c0 + c1*d + c2*d*w
            CostoEnvio = 0;
            if (pedido.EsDomicilio && pedido.TieneDistancia)
            {
                CalculadoraDomicilio calculadora = new CalculadoraDomicilio();
                double costo = calculadora.Costo(pedido.DistanciaKm.Value, pedido.PesoTotalKg);
                CostoEnvio = Math.Round((decimal)costo, 0);
            }
        }

        /// Factura de una venta ya registrada en el historial, usa el numero, la fecha, el usuario
        /// y el costo de envio guardados (no se vuelven a calcular).
        public Factura(Pedido pedido, Venta venta)
        {
            if (pedido == null)
                throw new ArgumentNullException("pedido");
            if (venta == null)
                throw new ArgumentNullException("venta");

            Pedido = pedido;
            Numero = venta.Id;
            FechaEmision = venta.Fecha;
            AtendidoPor = venta.AtendidoPor;
            CostoEnvio = venta.CostoEnvio;
        }

        ///
        /// Dibuja la factura dentro del rectangulo "area" y devuelve la altura que ocupo.
        ///
        public float Dibujar(Graphics g, RectangleF area)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            float x = area.Left;
            float ancho = area.Width;
            float y = area.Top;

            using (Font fNegocio = new Font("Segoe UI", 17F, FontStyle.Bold))
            using (Font fTituloFactura = new Font("Segoe UI", 12F, FontStyle.Bold))
            using (Font fNormal = new Font("Segoe UI", 9.5F))
            using (Font fNegrita = new Font("Segoe UI", 9.5F, FontStyle.Bold))
            using (Font fPequena = new Font("Segoe UI", 8F))
            using (Font fEtiqueta = new Font("Segoe UI", 7.5F, FontStyle.Bold))
            using (Font fTotal = new Font("Segoe UI", 13F, FontStyle.Bold))
            using (SolidBrush bOscuro = new SolidBrush(AzulOscuro))
            using (SolidBrush bTexto = new SolidBrush(TextoNormal))
            using (SolidBrush bSuave = new SolidBrush(TextoSuave))
            using (SolidBrush bBlanco = new SolidBrush(Color.White))
            using (SolidBrush bFondo = new SolidBrush(FondoSuave))
            using (SolidBrush bAlterna = new SolidBrush(FilaAlterna))
            using (SolidBrush bVerde = new SolidBrush(Verde))
            using (Pen lapizLinea = new Pen(Linea, 1F))
            using (Pen lapizOscuro = new Pen(AzulOscuro, 2F))
            {
                float altoNormal = fNormal.GetHeight(g);
                float altoPequena = fPequena.GetHeight(g);

                // ENCABEZADO
                // Izquierda: datos del negocio
                float yNegocio = y;
                g.DrawString(Configuracion.NombreNegocio, fNegocio, bOscuro, x, yNegocio);
                yNegocio += fNegocio.GetHeight(g);

                List<string> datosNegocio = new List<string>();
                if (Configuracion.NitNegocio != "") datosNegocio.Add("NIT " + Configuracion.NitNegocio);
                if (Configuracion.DireccionNegocio != "") datosNegocio.Add(Configuracion.DireccionNegocio);
                if (Configuracion.TelefonoNegocio != "") datosNegocio.Add("Tel. " + Configuracion.TelefonoNegocio);
                if (datosNegocio.Count == 0) datosNegocio.Add("Minimercado de barrio");
                foreach (string dato in datosNegocio)
                {
                    g.DrawString(dato, fPequena, bSuave, x, yNegocio);
                    yNegocio += altoPequena;
                }

                // Derecha: recuadro oscuro con el titulo y el numero
                float anchoCaja = ancho * 0.36f;
                float xCaja = x + ancho - anchoCaja;
                float altoCaja = fTituloFactura.GetHeight(g) + altoNormal + 16;
                g.FillRectangle(bOscuro, xCaja, y, anchoCaja, altoCaja);
                using (StringFormat centrado = new StringFormat())
                {
                    centrado.Alignment = StringAlignment.Center;
                    g.DrawString("FACTURA DE VENTA", fTituloFactura, bBlanco,
                                 new RectangleF(xCaja, y + 6, anchoCaja, fTituloFactura.GetHeight(g)), centrado);
                    g.DrawString("N.º " + Numero, fNormal, bBlanco,
                                 new RectangleF(xCaja, y + 6 + fTituloFactura.GetHeight(g), anchoCaja, altoNormal), centrado);
                }
                float yFecha = y + altoCaja + 4;
                DibujarDerecha(g, "Fecha de emisión: " + FechaEmision.ToString("dd/MM/yyyy  h:mm tt", Configuracion.Cultura),
                               fPequena, bSuave, x + ancho, yFecha);

                y = Math.Max(yNegocio, yFecha + altoPequena) + 12;
                g.DrawLine(lapizOscuro, x, y, x + ancho, y);
                y += 12;

                //--- 2. CLIENTE Y PEDIDO
                float mitad = ancho / 2f;
                float yCliente = DibujarBloque(g, "CLIENTE", new string[,] {
                        { "Nombre", Pedido.Cliente },
                        { "Teléfono", Pedido.Telefono },
                        { "Dirección", Pedido.Direccion },
                        { "Barrio", Pedido.Barrio } },
                    x, y, mitad - 12, fEtiqueta, fNormal, fNegrita, bSuave, bTexto);

                string fechaPedido = Pedido.Fecha.ToString("dd/MM/yyyy  h:mm tt", Configuracion.Cultura);
                float yPedido = DibujarBloque(g, "PEDIDO", new string[,] {
                        { "Número", Pedido.Id },
                        { "Fecha del pedido", fechaPedido },
                        { "Prioridad", Pedido.TextoPrioridad },
                        { "Entrega", Pedido.TextoModalidad } },
                    x + mitad + 12, y, mitad - 12, fEtiqueta, fNormal, fNegrita, bSuave, bTexto);

                y = Math.Max(yCliente, yPedido) + 14;

                //--- 3. TABLA DE PRODUCTOS
                // Anchos de columna como proporcion del ancho total
                float[] proporciones = { 0.13f, 0.43f, 0.10f, 0.17f, 0.17f };
                string[] titulos = { "Código", "Descripción", "Cant.", "Precio unit.", "Subtotal" };
                bool[] aLaDerecha = { false, false, true, true, true };
                float[] xs = new float[proporciones.Length + 1];
                xs[0] = x;
                for (int i = 0; i < proporciones.Length; i++)
                    xs[i + 1] = xs[i] + ancho * proporciones[i];

                float altoFila = altoNormal + 10;
                g.FillRectangle(bOscuro, x, y, ancho, altoFila);
                for (int i = 0; i < titulos.Length; i++)
                    DibujarCelda(g, titulos[i], fNegrita, bBlanco, xs[i], y, xs[i + 1] - xs[i], altoFila, aLaDerecha[i]);
                y += altoFila;

                int numeroFila = 0;
                foreach (DetallePedido d in Pedido.Detalles)
                {
                    if (numeroFila % 2 == 1)
                        g.FillRectangle(bAlterna, x, y, ancho, altoFila);

                    string[] valores = { d.ProductoId, d.NombreProducto, d.Cantidad.ToString(),
                                         Tool.Moneda(d.PrecioUnitario), Tool.Moneda(d.Subtotal) };
                    for (int i = 0; i < valores.Length; i++)
                        DibujarCelda(g, valores[i], fNormal, bTexto, xs[i], y, xs[i + 1] - xs[i], altoFila, aLaDerecha[i]);

                    y += altoFila;
                    g.DrawLine(lapizLinea, x, y, x + ancho, y);
                    numeroFila++;
                }
                y += 14;

                //--- 4. TOTALES (derecha) Y NOTA (izquierda)
                float anchoTotales = ancho * 0.44f;
                float xTotales = x + ancho - anchoTotales;
                float yTotales = y;

                string unidades = Pedido.TotalUnidades == 1 ? "1 unidad" : Pedido.TotalUnidades + " unidades";
                yTotales = DibujarLineaTotal(g, "Subtotal (" + unidades + ")", Tool.Moneda(SubtotalProductos),
                                             fNormal, bTexto, xTotales, yTotales, anchoTotales);

                if (Pedido.EsDomicilio)
                {
                    string envio = "Domicilio (" + Tool.Numero(Pedido.DistanciaKm ?? 0) + " km · " +
                                   Tool.Numero(Pedido.PesoTotalKg) + " kg)";
                    yTotales = DibujarLineaTotal(g, envio, Tool.Moneda(CostoEnvio), fNormal, bTexto,
                                                 xTotales, yTotales, anchoTotales);
                }
                else
                {
                    yTotales = DibujarLineaTotal(g, "Domicilio", "No aplica", fNormal, bSuave,
                                                 xTotales, yTotales, anchoTotales);
                }

                yTotales += 4;
                float altoTotal = fTotal.GetHeight(g) + 14;
                g.FillRectangle(bFondo, xTotales, yTotales, anchoTotales, altoTotal);
                g.DrawLine(lapizOscuro, xTotales, yTotales, xTotales + anchoTotales, yTotales);
                g.DrawString("TOTAL A PAGAR", fNegrita, bOscuro, xTotales + 8, yTotales + (altoTotal - altoNormal) / 2f);
                DibujarDerecha(g, Tool.Moneda(TotalAPagar), fTotal, bOscuro, xTotales + anchoTotales - 8,
                               yTotales + 7);
                yTotales += altoTotal;

                // Nota de la entrega a la izquierda de los totales
                float anchoNota = ancho - anchoTotales - 24;
                string nota;
                if (Pedido.EsDomicilio)
                {
                    CalculadoraDomicilio c = new CalculadoraDomicilio();
                    nota = "ENTREGA A DOMICILIO\n" +
                           Pedido.Direccion + ", " + Pedido.Barrio + "\n\n" +
                           "Costo del envío con el modelo\nC(d, w) = c0 + c1·d + c2·d·w\n" +
                           "= " + Tool.Moneda((decimal)c.C0) + " + " + Tool.Moneda((decimal)c.C1) + " × " +
                           Tool.Numero(Pedido.DistanciaKm ?? 0) + " km + " + Tool.Moneda((decimal)c.C2) + " × " +
                           Tool.Numero(Pedido.DistanciaKm ?? 0) + " km × " + Tool.Numero(Pedido.PesoTotalKg) + " kg" +
                           "\n= " + Tool.Moneda(CostoEnvio);
                }
                else
                {
                    nota = "RECOGIDA EN TIENDA\n" +
                           "El cliente recoge el pedido en el minimercado.\nNo se cobra domicilio.";
                }
                SizeF tamNota = g.MeasureString(nota, fPequena, (int)(anchoNota - 20));
                float altoNota = tamNota.Height + 16;
                g.FillRectangle(bFondo, x, y, anchoNota, altoNota);
                g.FillRectangle(bVerde, x, y, 4, altoNota);
                g.DrawString(nota, fPequena, bTexto, new RectangleF(x + 12, y + 8, anchoNota - 20, tamNota.Height + 4));

                y = Math.Max(yTotales, y + altoNota) + 26;

                //--- 5. PIE
                g.DrawLine(lapizLinea, x, y, x + ancho, y);
                y += 10;
                using (StringFormat centrado = new StringFormat())
                {
                    centrado.Alignment = StringAlignment.Center;
                    g.DrawString("¡Gracias por su compra!", fNegrita, bOscuro, new RectangleF(x, y, ancho, altoNormal + 2), centrado);
                    y += altoNormal + 2;
                    g.DrawString("Atendido por: " + AtendidoPor + "   ·   Documento generado por SIGLO 360",
                                 fPequena, bSuave, new RectangleF(x, y, ancho, altoPequena + 2), centrado);
                    y += altoPequena + 2;
                }
            }

            return y - area.Top;
        }

        //---- auxiliares de dibujo

        ///Bloque con titulo pequeño en mayusculas y pares "etiqueta: valor". Devuelve la y final
        private static float DibujarBloque(Graphics g, string titulo, string[,] filas, float x, float y, float ancho,
                                           Font fEtiqueta, Font fNormal, Font fNegrita, Brush bSuave, Brush bTexto)
        {
            g.DrawString(titulo, fEtiqueta, bSuave, x, y);
            y += fEtiqueta.GetHeight(g) + 4;

            float anchoEtiqueta = ancho * 0.36f;
            for (int i = 0; i < filas.GetLength(0); i++)
            {
                string valor = string.IsNullOrWhiteSpace(filas[i, 1]) ? "-" : filas[i, 1];
                SizeF tam = g.MeasureString(valor, fNegrita, (int)(ancho - anchoEtiqueta));
                g.DrawString(filas[i, 0], fNormal, bSuave, x, y);
                g.DrawString(valor, fNegrita, bTexto, new RectangleF(x + anchoEtiqueta, y, ancho - anchoEtiqueta, tam.Height + 2));
                y += Math.Max(fNormal.GetHeight(g), tam.Height) + 3;
            }
            return y;
        }

        ///Texto dentro de una celda de la tabla, sin salirse (pone "..." si no cabe)
        private static void DibujarCelda(Graphics g, string texto, Font fuente, Brush pincel,
                                         float x, float y, float ancho, float alto, bool aLaDerecha)
        {
            using (StringFormat formato = new StringFormat())
            {
                formato.Alignment = aLaDerecha ? StringAlignment.Far : StringAlignment.Near;
                formato.LineAlignment = StringAlignment.Center;
                formato.Trimming = StringTrimming.EllipsisCharacter;
                formato.FormatFlags = StringFormatFlags.NoWrap;
                g.DrawString(texto, fuente, pincel, new RectangleF(x + 6, y, ancho - 12, alto), formato);
            }
        }

        ///Renglon de totales: concepto a la izquierda y valor a la derecha. Devuelve la y siguiente
        private static float DibujarLineaTotal(Graphics g, string concepto, string valor, Font fuente, Brush pincel,
                                               float x, float y, float ancho)
        {
            float alto = fuente.GetHeight(g) + 6;
            g.DrawString(concepto, fuente, pincel, new RectangleF(x + 8, y + 3, ancho * 0.72f, alto));
            DibujarDerecha(g, valor, fuente, pincel, x + ancho - 8, y + 3);
            return y + alto;
        }

        ///Escribe un texto que termina en la coordenada xDerecha
        private static void DibujarDerecha(Graphics g, string texto, Font fuente, Brush pincel, float xDerecha, float y)
        {
            SizeF tam = g.MeasureString(texto, fuente);
            g.DrawString(texto, fuente, pincel, xDerecha - tam.Width, y);
        }
    }
}
