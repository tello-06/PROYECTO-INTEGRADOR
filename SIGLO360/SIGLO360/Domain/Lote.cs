using System;
using System.Globalization;
using SIGLO360.Contracts;

namespace SIGLO360.Domain
{
    public class Lote : IEntity<string>, ISerialize
    {
        private const string FormatoFecha = "yyyy-MM-dd";

        public string Id { get; set; }                     
        public string ProductoId { get; set; }
        public int Cantidad { get; set; }                  
        public DateTime? FechaVencimiento { get; set; }    
        public DateTime FechaIngreso { get; set; }        

        public Lote()
        {
            Id = string.Empty;
            ProductoId = string.Empty;
            FechaIngreso = DateTime.Today;
        }

        public Lote(string id, string productoId, int cantidad, DateTime? fechaVencimiento, DateTime fechaIngreso)
        {
            Id = id;
            ProductoId = productoId;
            Cantidad = cantidad;
            FechaVencimiento = fechaVencimiento;
            FechaIngreso = fechaIngreso;
        }

        // Propiedades calculadas

        public bool EstaVencido
        {
            get { return FechaVencida(FechaVencimiento); }
        }

        public bool PorVencer
        {
            get { return FechaPorVencer(FechaVencimiento); }
        }

        public string TextoVencimiento
        {
            get { return TextoDeVencimiento(FechaVencimiento); }
        }

        // Reglas de fechas (static: tambien las usa Existencia con la fecha mas proxima)

        // Dias que faltan desde hoy hasta una fecha (negativo si ya paso; null si no hay fecha)
        public static int? DiasHasta(DateTime? fecha)
        {
            if (!fecha.HasValue)
                return null;
            return (fecha.Value.Date - DateTime.Today).Days;
        }

        // Ya paso la fecha (vencer HOY todavia no cuenta como vencido)
        public static bool FechaVencida(DateTime? fecha)
        {
            int? dias = DiasHasta(fecha);
            return dias.HasValue && dias.Value < 0;
        }

        // Vence hoy o dentro de los proximos dias de aviso (Configuracion.DiasAvisoVencimiento)
        public static bool FechaPorVencer(DateTime? fecha)
        {
            int? dias = DiasHasta(fecha);
            return dias.HasValue && dias.Value >= 0 && dias.Value <= Tools.Configuracion.DiasAvisoVencimiento;
        }

        // Texto corto: "Vencido hace 3 días", "Vence hoy", "Vence en 5 días"
        public static string TextoDeVencimiento(DateTime? fecha)
        {
            int? diasHasta = DiasHasta(fecha);
            if (!diasHasta.HasValue) return "Sin fecha de vencimiento";
            int dias = diasHasta.Value;
            if (dias < -1) return "Vencido hace " + (-dias) + " días";
            if (dias == -1) return "Venció ayer";
            if (dias == 0) return "Vence hoy";
            if (dias == 1) return "Vence mañana";
            return "Vence en " + dias + " días";
        }

        // ISerialize

        public string Serialize()
        {
            CultureInfo inv = CultureInfo.InvariantCulture;
            return Id + ";" + ProductoId + ";" + Cantidad + ";" +
                   (FechaVencimiento.HasValue ? FechaVencimiento.Value.ToString(FormatoFecha, inv) : "") + ";" +
                   FechaIngreso.ToString(FormatoFecha, inv);
        }

        public void Deserialize(string textCsv)
        {
            string[] partes = textCsv.Split(';');
            if (partes.Length != 5)
                throw new FormatException("Línea de lote inválida: " + textCsv);

            CultureInfo inv = CultureInfo.InvariantCulture;
            Id = partes[0];
            ProductoId = partes[1];
            Cantidad = int.Parse(partes[2]);
            FechaVencimiento = partes[3] == string.Empty ? (DateTime?)null : DateTime.ParseExact(partes[3], FormatoFecha, inv);
            FechaIngreso = DateTime.ParseExact(partes[4], FormatoFecha, inv);
        }

        public override string ToString()
        {
            return Id + " - " + Cantidad + " und";
        }
    }
}
