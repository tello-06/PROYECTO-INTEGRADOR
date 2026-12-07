using System;
using System.Globalization;
using SIGLO360.Contracts;

namespace SIGLO360.Domain
{
    public class Venta : IEntity<string>, ISerialize
    {
        private const string FormatoFecha = "yyyy-MM-dd HH:mm:ss";

        public string Id { get; set; }               // numero de la factura: FV-PD0008
        public string PedidoId { get; set; }
        public DateTime Fecha { get; set; }          // fecha y hora de emision de la factura
        public string Cliente { get; set; }
        public ModalidadEntrega Modalidad { get; set; }
        public int Unidades { get; set; }
        public decimal Subtotal { get; set; }        // valor de los productos
        public decimal CostoEnvio { get; set; }      // domicilio C(d,w); 0 si se recogio en tienda
        public double? DistanciaKm { get; set; }     // null si no aplica o no se registro
        public double PesoKg { get; set; }
        public string AtendidoPor { get; set; }

        public Venta()
        {
            Id = string.Empty;
            PedidoId = string.Empty;
            Fecha = DateTime.Now;
            Cliente = string.Empty;
            Modalidad = ModalidadEntrega.EnTienda;
            AtendidoPor = "-";
        }

        // Total de la factura = productos + domicilio
        public decimal Total
        {
            get { return Subtotal + CostoEnvio; }
        }

        public bool EsDomicilio
        {
            get { return Modalidad == ModalidadEntrega.Domicilio; }
        }

        public string TextoModalidad
        {
            get { return EsDomicilio ? "Domicilio" : "Tienda"; }
        }

        // ISerialize

        public string Serialize()
        {
            CultureInfo inv = CultureInfo.InvariantCulture;
            return Id + ";" + PedidoId + ";" + Fecha.ToString(FormatoFecha, inv) + ";" + Cliente + ";" +
                   Modalidad + ";" + Unidades + ";" + Subtotal.ToString(inv) + ";" + CostoEnvio.ToString(inv) + ";" +
                   (DistanciaKm.HasValue ? DistanciaKm.Value.ToString(inv) : "") + ";" +
                   PesoKg.ToString(inv) + ";" + AtendidoPor;
        }

        public void Deserialize(string textCsv)
        {
            string[] partes = textCsv.Split(';');
            if (partes.Length != 11)
                throw new FormatException("Línea de venta inválida: " + textCsv);

            CultureInfo inv = CultureInfo.InvariantCulture;
            Id = partes[0];
            PedidoId = partes[1];
            Fecha = DateTime.ParseExact(partes[2], FormatoFecha, inv);
            Cliente = partes[3];
            Modalidad = (ModalidadEntrega)Enum.Parse(typeof(ModalidadEntrega), partes[4]);
            Unidades = int.Parse(partes[5]);
            Subtotal = decimal.Parse(partes[6], inv);
            CostoEnvio = decimal.Parse(partes[7], inv);
            DistanciaKm = partes[8] == string.Empty ? (double?)null : double.Parse(partes[8], inv);
            PesoKg = double.Parse(partes[9], inv);
            AtendidoPor = partes[10];
        }

        public override string ToString()
        {
            return Id + " - " + Cliente;
        }
    }
}
