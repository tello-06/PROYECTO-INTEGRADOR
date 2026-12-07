using System;
using System.Collections.Generic;
using SIGLO360.Domain;
using SIGLO360.Tools;

namespace SIGLO360.Infraestructure
{

    // HISTORIAL DE VENTAS (Singleton, igual que los demas repositorios).
    // Cada vez que se despacha un pedido se genera su factura de venta y aqui se guarda
    // un registro en Datos\ventas.txt. Las ventas no se modifican ni se eliminan:
    // el historial solo crece.
    public class RepositoryVenta : Repository<Venta, string>
    {
        private static RepositoryVenta instance;

        public static RepositoryVenta GetInstance()
        {
            if (instance == null)
                instance = new RepositoryVenta();
            return instance;
        }

        private RepositoryVenta() : base(Configuracion.ArchivoVentas)
        {
            // Los pedidos que ya se habian despachado antes de existir el historial
            // (versiones anteriores o datos de ejemplo) tambien se agregan.
            if (AgregarVentasAnteriores() > 0)
                Commit();
        }

        // Guarda la factura de venta de un pedido recien despachado y la devuelve
        // Un pedido tiene una sola factura: si ya estaba registrada no se repite

        public Venta RegistrarVenta(Pedido pedido)
        {
            if (pedido == null)
                throw new ArgumentNullException("pedido");
            if (pedido.Estado != EstadoPedido.Despachado && pedido.Estado != EstadoPedido.Entregado)
                throw new InvalidOperationException("Solo los pedidos despachados generan factura de venta.");

            Venta existente = BuscarPorPedido(pedido.Id);
            if (existente != null)
                return existente;

            Venta venta = CrearVenta(new Factura(pedido));     // fecha actual y usuario de la sesion
            Add(venta);
            Commit();
            return venta;
        }

        // Venta (factura) de un pedido, null si ese pedido no se ha vendido
        public Venta BuscarPorPedido(string pedidoId)
        {
            foreach (Venta v in _cache)
            {
                if (v.PedidoId == pedidoId)
                    return v;
            }
            return null;
        }

        // Todas las ventas, de la mas reciente a la mas antigua (ordenamiento por fecha)
        public List<Venta> Historial()
        {
            List<Venta> lista = new List<Venta>(_cache);
            lista.Sort((a, b) => b.Fecha.CompareTo(a.Fecha));
            return lista;
        }

        // Crea la venta de cada pedido Despachado o Entregado que todavia no tenga factura.
        // Como de esos pedidos no se conoce la hora exacta del despacho, se usa la fecha del pedido.
        // Devuelve cuantas ventas se agregaron.
        private int AgregarVentasAnteriores()
        {
            int agregadas = 0;
            foreach (Pedido p in RepositoryPedido.GetInstance().GetAll())
            {
                bool vendido = p.Estado == EstadoPedido.Despachado || p.Estado == EstadoPedido.Entregado;
                if (vendido && BuscarPorPedido(p.Id) == null)
                {
                    Add(CrearVenta(new Factura(p, p.Fecha, "-")));
                    agregadas++;
                }
            }
            return agregadas;
        }

        // Copia los datos de la factura en un registro del historial
        private static Venta CrearVenta(Factura factura)
        {
            Pedido pedido = factura.Pedido;
            Venta venta = new Venta();
            venta.Id = factura.Numero;
            venta.PedidoId = pedido.Id;
            venta.Fecha = factura.FechaEmision;
            venta.Cliente = pedido.Cliente;
            venta.Modalidad = pedido.EsDomicilio ? ModalidadEntrega.Domicilio : ModalidadEntrega.EnTienda;
            venta.Unidades = pedido.TotalUnidades;
            venta.Subtotal = factura.SubtotalProductos;
            venta.CostoEnvio = factura.CostoEnvio;
            venta.DistanciaKm = pedido.EsDomicilio ? pedido.DistanciaKm : null;
            venta.PesoKg = pedido.PesoTotalKg;
            venta.AtendidoPor = factura.AtendidoPor;
            return venta;
        }
    }
}
