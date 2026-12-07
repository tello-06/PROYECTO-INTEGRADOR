using System.Collections.Generic;
using System.Drawing;
using System.Threading;
using System.Windows.Forms;

namespace SIGLO360.Tools
{
    public static class Tool
    {
        // Muestra un mensaje en la barra de estado y llena la barra de progreso
        public static void MostrarMensajeBarraEstado(ToolStripStatusLabel etiqueta, ToolStripProgressBar progreso, string msg)
        {
            etiqueta.Text = msg;
            progreso.Visible = true;
            progreso.Value = 0;
            for (int i = 0; i < 10; i++)
            {
                progreso.Value = progreso.Value + 10;
                Thread.Sleep(15);
                progreso.GetCurrentParent().Refresh();
            }
            progreso.Visible = false;
        }

        public static bool EsNumero(string texto)
        {
            long numero;
            return long.TryParse(texto, out numero);
        }
 
        public static bool EsTextoValido(string texto)
        {
            return !string.IsNullOrWhiteSpace(texto) && !texto.Contains(";") && !texto.Contains("|") && !texto.Contains(":");
        }

        public static string Moneda(decimal valor)
        {
            return valor.ToString("C0", Configuracion.Cultura);
        }

        // Convierte un texto en un numero positivo o cero (acepta "2,5" o "2.5").
        // Devuelve false si esta vacio, no es un numero o es negativo.
        public static bool LeerNumeroNoNegativo(string texto, out double valor)
        {
            string limpio = texto.Trim().Replace(',', '.');
            bool esNumero = double.TryParse(limpio, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out valor);
            return esNumero && valor >= 0 && !double.IsInfinity(valor);
        }

        //Numero con decimales solo si los tiene: 12 -> "12", 2,5 -> "2,5", 0,125 -> "0,125"
        public static string Numero(double valor)
        {
            return valor.ToString("0.###", Configuracion.Cultura);
        }

        //Genera el codigo del siguiente producto
        public static string SiguienteCodigo(IEnumerable<string> codigos, string prefijo, int digitos)
        {
            int mayor = 0;
            foreach (string codigo in codigos)
            {
                if (!codigo.StartsWith(prefijo))
                    continue;

                int numero;
                if (int.TryParse(codigo.Substring(prefijo.Length), out numero) && numero > mayor)
                    mayor = numero;
            }
            return prefijo + (mayor + 1).ToString(new string('0', digitos));
        }

        //Agrega un texto a la lista solo si no estaba (para llenar los ComboBox)
        public static void AgregarSinRepetir(List<string> lista, string texto)
        {
            if (!string.IsNullOrWhiteSpace(texto) && !lista.Contains(texto))
                lista.Add(texto);
        }

        //Da el mismo aspecto a todas las tablas del programa
        public static void EstilizarTabla(DataGridView tabla)
        {
            tabla.BackgroundColor = Color.White;
            tabla.BorderStyle = BorderStyle.None;
            tabla.ReadOnly = true;
            tabla.AllowUserToAddRows = false;
            tabla.AllowUserToDeleteRows = false;
            tabla.AllowUserToResizeRows = false;
            tabla.MultiSelect = false;
            tabla.RowHeadersVisible = false;
            tabla.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            tabla.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            tabla.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            tabla.GridColor = Color.FromArgb(225, 230, 238);
            tabla.EnableHeadersVisualStyles = false;
            tabla.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            tabla.ColumnHeadersHeight = 34;
            tabla.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(31, 42, 68);
            tabla.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            tabla.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(31, 42, 68);
            tabla.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            tabla.DefaultCellStyle.SelectionBackColor = Color.FromArgb(220, 235, 250);
            tabla.DefaultCellStyle.SelectionForeColor = Color.FromArgb(30, 41, 59);
            tabla.DefaultCellStyle.Font = new Font("Segoe UI", 9.5F);
            tabla.RowTemplate.Height = 28;
            tabla.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);
        }
    }
}
