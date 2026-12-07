using System;
using System.Globalization;

namespace SIGLO360.Domain
{
    // Una linea de un pedido: que producto, cuantas unidades, a que precio y cuanto pesa.
    // Se guarda el nombre, el precio y el peso del momento de la venta para que el pedido
    // no cambie si despues se modifica el producto.
    public class DetallePedido
    {
        public string ProductoId { get; set; }
        public string NombreProducto { get; set; }
        public int Cantidad { get; set; }
        public decimal PrecioUnitario { get; set; }
        public double PesoUnitarioKg { get; set; }   

        public DetallePedido(string productoId, string nombreProducto, int cantidad, decimal precioUnitario, double pesoUnitarioKg)
        {
            ProductoId = productoId;
            NombreProducto = nombreProducto;
            Cantidad = cantidad;
            PrecioUnitario = precioUnitario;
            PesoUnitarioKg = pesoUnitarioKg;
        }

        public decimal Subtotal
        {
            get { return Cantidad * PrecioUnitario; }
        }

        // Peso de la linea = unidades x peso de una unidad.
        public double PesoKg
        {
            get { return Cantidad * PesoUnitarioKg; }
        }

        // Formato dentro del archivo de pedidos:  P001:Leche Entera 1L:2:4200:1
        public string Serialize()
        {
            string nombreLimpio = NombreProducto.Replace(":", " ").Replace("|", " ");
            return ProductoId + ":" + nombreLimpio + ":" + Cantidad + ":" + PrecioUnitario.ToString(CultureInfo.InvariantCulture) +
                   ":" + PesoUnitarioKg.ToString(CultureInfo.InvariantCulture);
        }

        public static DetallePedido Deserialize(string texto)
        {
            string[] partes = texto.Split(':');
            if (partes.Length != 4 && partes.Length != 5)
                throw new FormatException("Detalle de pedido inválido: " + texto);

            double peso = partes.Length == 5 ? double.Parse(partes[4], CultureInfo.InvariantCulture) : 0;
            return new DetallePedido(partes[0], partes[1], int.Parse(partes[2]),
                                     decimal.Parse(partes[3], CultureInfo.InvariantCulture), peso);
        }
    }
}
