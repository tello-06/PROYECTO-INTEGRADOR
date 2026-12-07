using System;
using System.Collections.Generic;
using System.Globalization;
using SIGLO360.Contracts;

namespace SIGLO360.Domain
{
    // Estados de un pedido Pendiente, Despachado, Entregado
    // Solo un pedido Pendiente se puede Cancelar
    public enum EstadoPedido
    {
        Pendiente,
        Despachado,
        Entregado,
        Cancelado
    }

    // Como se entrega el pedido. Se elige al despacharlo:
    // EnTienda:  el cliente lo recoge en el minimercado (no hay costo de domicilio)
    // Domicilio: se envia a la direccion del cliente (se calcula el costo C(d,w))
    public enum ModalidadEntrega
    {
        PorDefinir,
        EnTienda,
        Domicilio
    }


    // Pedido de un cliente del barrio. Se guarda en Datos\pedidos.txt:
    // Id;Cliente;Telefono;Direccion;Barrio;Urgente;Fecha;Estado;Detalles;DistanciaKm;Modalidad
    // Los detalles van en una sola columna separados por "|".
    // Si la distancia no se ha registrado, esa columna queda vacia.
    public class Pedido : IEntity<string>, ISerialize
    {
        private const string FormatoFecha = "yyyy-MM-dd HH:mm:ss";

        public string Id { get; set; }
        public string Cliente { get; set; }
        public string Telefono { get; set; }
        public string Direccion { get; set; }
        public string Barrio { get; set; }
        public bool Urgente { get; set; }
        public DateTime Fecha { get; set; }
        public EstadoPedido Estado { get; set; }
        public List<DetallePedido> Detalles { get; set; }

        // Distancia en km entre el minimercado y la direccion de entrega.
        // Es "double?" (puede ser null): null significa que todavia no se ha registrado.
        // La escribe el usuario; el programa no conoce la ubicacion real de las direcciones.
        public double? DistanciaKm { get; set; }

        // En tienda o a domicilio (PorDefinir mientras el pedido no se despacha)
        public ModalidadEntrega Modalidad { get; set; }

        public Pedido()
        {
            Id = string.Empty;
            Cliente = string.Empty;
            Telefono = string.Empty;
            Direccion = string.Empty;
            Barrio = string.Empty;
            Fecha = DateTime.Now;
            Estado = EstadoPedido.Pendiente;
            Detalles = new List<DetallePedido>();
            DistanciaKm = null;
            Modalidad = ModalidadEntrega.PorDefinir;
        }

        public bool EsDomicilio
        {
            get { return Modalidad == ModalidadEntrega.Domicilio; }
        }

        public string TextoModalidad
        {
            get
            {
                if (Modalidad == ModalidadEntrega.EnTienda) return "Recogida en tienda";
                if (Modalidad == ModalidadEntrega.Domicilio) return "A domicilio";
                return "Por definir";
            }
        }

        public bool TieneDistancia
        {
            get { return DistanciaKm.HasValue; }
        }

        // Peso total del pedido en kg: suma del peso de cada linea.
        public double PesoTotalKg
        {
            get
            {
                double peso = 0;
                foreach (DetallePedido detalle in Detalles)
                    peso = peso + detalle.PesoKg;
                return peso;
            }
        }

        // Total a pagar: suma de los subtotales (se recorre la lista con un foreach).
        public decimal Total
        {
            get
            {
                decimal total = 0;
                foreach (DetallePedido detalle in Detalles)
                    total = total + detalle.Subtotal;
                return total;
            }
        }

        public int TotalUnidades
        {
            get
            {
                int unidades = 0;
                foreach (DetallePedido detalle in Detalles)
                    unidades = unidades + detalle.Cantidad;
                return unidades;
            }
        }

        public string TextoPrioridad
        {
            get { return Urgente ? "Urgente" : "Normal"; }
        }

        // Si el producto ya esta en el pedido se suma la cantidad, si no, se agrega una linea.
        public void AgregarDetalle(Producto producto, int cantidad)
        {
            foreach (DetallePedido detalle in Detalles)
            {
                if (detalle.ProductoId == producto.Id)
                {
                    detalle.Cantidad = detalle.Cantidad + cantidad;
                    return;
                }
            }
            Detalles.Add(new DetallePedido(producto.Id, producto.Nombre, cantidad, producto.Precio, producto.PesoKg));
        }

        public string Serialize()
        {
            // Los detalles se unen en un solo texto: P001:Leche:2:4200:1|P003:Aceite:1:11500:0.92
            List<string> textosDetalle = new List<string>();
            foreach (DetallePedido detalle in Detalles)
                textosDetalle.Add(detalle.Serialize());

            return Id + ";" + Cliente + ";" + Telefono + ";" + Direccion + ";" + Barrio + ";" +
                   (Urgente ? "Urgente" : "Normal") + ";" +
                   Fecha.ToString(FormatoFecha, CultureInfo.InvariantCulture) + ";" +
                   Estado + ";" + string.Join("|", textosDetalle) + ";" +
                   (TieneDistancia ? DistanciaKm.Value.ToString(CultureInfo.InvariantCulture) : "") + ";" +
                   Modalidad;
        }

        public void Deserialize(string textCsv)
        {
            string[] partes = textCsv.Split(';');
 
            if (partes.Length < 9 || partes.Length > 11)
                throw new FormatException("Línea de pedido inválida: " + textCsv);

            Id = partes[0];
            Cliente = partes[1];
            Telefono = partes[2];
            Direccion = partes[3];
            Barrio = partes[4];
            Urgente = partes[5] == "Urgente";
            Fecha = DateTime.ParseExact(partes[6], FormatoFecha, CultureInfo.InvariantCulture);
            Estado = (EstadoPedido)Enum.Parse(typeof(EstadoPedido), partes[7]);

            Detalles = new List<DetallePedido>();
            if (partes[8] != string.Empty)
            {
                string[] textosDetalle = partes[8].Split('|');
                foreach (string texto in textosDetalle)
                    Detalles.Add(DetallePedido.Deserialize(texto));
            }

            DistanciaKm = null;
            if (partes.Length >= 10 && partes[9] != string.Empty)
                DistanciaKm = double.Parse(partes[9], CultureInfo.InvariantCulture);

            if (partes.Length == 11)
            {
                Modalidad = (ModalidadEntrega)Enum.Parse(typeof(ModalidadEntrega), partes[10]);
            }
            else
            {
                bool yaSalio = Estado == EstadoPedido.Despachado || Estado == EstadoPedido.Entregado;
                Modalidad = yaSalio ? ModalidadEntrega.Domicilio : ModalidadEntrega.PorDefinir;
            }
        }

        public override string ToString()
        {
            return Id + " - " + Cliente + " (" + Estado + ")";
        }
    }
}
