using System;
using System.Collections.Generic;
using SIGLO360.Domain;
using SIGLO360.EstructurasDatos;
using SIGLO360.Tools;

namespace SIGLO360.Infraestructure
{
    // Repositorio de pedidos (Singleton). Ademas del CRUD tiene las reglas de los pedidos:
    //  - Crear: el pedido queda Pendiente y "aparta" unidades (todavia no descuenta stock)
    //  - Despachar: en tienda o a domicilio; se descuenta el stock y la factura queda en el historial de ventas
    //  - Entregar o Cancelar
    //  - Registrar la distancia (km) de la direccion de entrega
    public class RepositoryPedido : Repository<Pedido, string>
    {
        private static RepositoryPedido instance;

        public static RepositoryPedido GetInstance()
        {
            if (instance == null)
                instance = new RepositoryPedido();
            return instance;
        }

        private RepositoryPedido() : base(Configuracion.ArchivoPedidos)
        {
            if (_store.ArchivoNuevo)
            {
                CargarDatosDeEjemplo();
                Commit();
            }
        }

        public string GenerarCodigo()
        {
            List<string> codigos = new List<string>();
            foreach (Pedido p in _cache)
                codigos.Add(p.Id);
            return Tool.SiguienteCodigo(codigos, "PD", 4);
        }

        //  COLA DE DESPACHO
        // Pedidos pendientes en el orden en que se van a despachar:
        // primero los urgentes y despues los normales; en cada grupo, el mas antiguo primero.
        public Cola<Pedido> ColaDeDespacho()
        {
            // 1) Pedidos pendientes ordenados por fecha (el mas antiguo primero)
            List<Pedido> pendientes = new List<Pedido>();
            foreach (Pedido p in _cache)
            {
                if (p.Estado == EstadoPedido.Pendiente)
                    pendientes.Add(p);
            }
            pendientes.Sort((a, b) => a.Fecha.CompareTo(b.Fecha));

            // 2) Se reparten en dos colas
            Cola<Pedido> urgentes = new Cola<Pedido>();
            Cola<Pedido> normales = new Cola<Pedido>();
            foreach (Pedido p in pendientes)
            {
                if (p.Urgente)
                    urgentes.Encolar(p);
                else
                    normales.Encolar(p);
            }

            // 3) Se unen: primero todos los urgentes
            Cola<Pedido> cola = new Cola<Pedido>();
            while (!urgentes.EstaVacia)
                cola.Encolar(urgentes.Desencolar());
            while (!normales.EstaVacia)
                cola.Encolar(normales.Desencolar());
            return cola;
        }

        // Turno de un pedido en la cola (1 = el siguiente). 0 si no esta en la cola
        public int TurnoEnCola(string pedidoId)
        {
            List<Pedido> enOrden = ColaDeDespacho().ALista();
            for (int i = 0; i < enOrden.Count; i++)
            {
                if (enOrden[i].Id == pedidoId)
                    return i + 1;
            }
            return 0;
        }

        //  STOCK

        // Unidades de un producto apartadas en pedidos pendientes
        public int StockReservado(string productoId)
        {
            int reservado = 0;
            foreach (Pedido p in _cache)
            {
                if (p.Estado != EstadoPedido.Pendiente)
                    continue;

                foreach (DetallePedido d in p.Detalles)
                {
                    if (d.ProductoId == productoId)
                        reservado = reservado + d.Cantidad;
                }
            }
            return reservado;
        }

        // Lo que se puede ofrecer en un pedido nuevo (ver Existencia.Disponible)
        public int StockDisponible(Producto producto)
        {
            // El inventario calcula: stock fisico, vencido, apartado (nunca menor que 0)
            return ConsultaInventario.De(producto).Disponible;
        }

        // True si el producto esta en un pedido sin entregar (no se puede eliminar)
        public bool ProductoEnPedidosActivos(string productoId)
        {
            foreach (Pedido p in _cache)
            {
                if (p.Estado != EstadoPedido.Pendiente && p.Estado != EstadoPedido.Despachado)
                    continue;

                foreach (DetallePedido d in p.Detalles)
                {
                    if (d.ProductoId == productoId)
                        return true;
                }
            }
            return false;
        }

        //  OPERACIONES
        // Valida y agrega un pedido nuevo. Lanza una excepcion si algo no cumple
        public void CrearPedido(Pedido pedido)
        {
            if (pedido.Detalles.Count == 0)
                throw new InvalidOperationException("El pedido no tiene productos.");
            if (pedido.TieneDistancia && pedido.DistanciaKm.Value < 0)
                throw new InvalidOperationException("La distancia no puede ser negativa.");

            RepositoryProducto productos = RepositoryProducto.GetInstance();
            foreach (DetallePedido d in pedido.Detalles)
            {
                Producto producto = productos.GetById(d.ProductoId);
                if (producto == null)
                    throw new InvalidOperationException("El producto " + d.ProductoId + " ya no existe.");
                if (d.Cantidad > StockDisponible(producto))
                    throw new InvalidOperationException("No hay suficiente " + producto.Nombre +
                                                        ". Disponibles: " + StockDisponible(producto));
            }

            pedido.Estado = EstadoPedido.Pendiente;
            Add(pedido);
            Commit();
        }

        /// Despacha el pedido elegido:
        /// EnTienda: el cliente lo recoge en el minimercado (no se calcula domicilio).
        /// Domicilio: se envia a la direccion del cliente; debe tener la distancia registrada
        /// porque con ella se calcula el costo del domicilio.
        /// Descuenta las unidades de los lotes (FEFO), lo marca como Despachado y guarda lotes y pedidos.
        public Pedido Despachar(string pedidoId, ModalidadEntrega modalidad)
        {
            Pedido pedido = GetById(pedidoId);
            if (pedido == null || pedido.Estado != EstadoPedido.Pendiente)
                throw new InvalidOperationException("Solo se pueden despachar pedidos pendientes.");
            if (modalidad == ModalidadEntrega.PorDefinir)
                throw new InvalidOperationException("Elija si el pedido se entrega en tienda o a domicilio.");
            if (modalidad == ModalidadEntrega.Domicilio && !pedido.TieneDistancia)
                throw new InvalidOperationException("Para enviar el pedido a domicilio registre la distancia en km.");

            RepositoryProducto productos = RepositoryProducto.GetInstance();
            RepositoryLote lotes = RepositoryLote.GetInstance();

            // El historial de ventas se obtiene ANTES de cambiar el pedido: la primera vez que se
            // crea, agrega los pedidos que ya estaban despachados, y este todavia esta Pendiente.
            RepositoryVenta ventas = RepositoryVenta.GetInstance();

            // Primero se revisa que haya stock de TODO (si falta algo no se descuenta nada)
            foreach (DetallePedido d in pedido.Detalles)
            {
                Producto producto = productos.GetById(d.ProductoId);
                if (producto == null)
                    throw new InvalidOperationException("El pedido " + pedido.Id + " tiene un producto que ya no existe. Cancélelo.");
                // Solo se venden unidades vigentes: los lotes vencidos no cuentan
                int vendibles = lotes.UnidadesVendibles(producto.Id);
                if (vendibles < d.Cantidad)
                {
                    int vencidas = lotes.UnidadesVencidas(producto.Id);
                    throw new InvalidOperationException("No se puede despachar " + pedido.Id + ": de " + producto.Nombre +
                                                        " hay " + vendibles + " unidades vigentes y se piden " + d.Cantidad + "." +
                                                        (vencidas > 0 ? "\n(" + vencidas + " unidades están vencidas y no se pueden vender.)" : ""));
                }
            }

            // Ahora si se descuenta, de los lotes que vencen primero (FEFO)
            foreach (DetallePedido d in pedido.Detalles)
            {
                Producto producto = productos.GetById(d.ProductoId);
                lotes.Descontar(producto, d.Cantidad);
            }

            pedido.Modalidad = modalidad;
            pedido.Estado = EstadoPedido.Despachado;
            lotes.Commit();                     // el inventario (lotes.txt) y el pedido se guardan juntos
            Commit();

            ventas.RegistrarVenta(pedido);      // factura de venta en el historial (Datos\ventas.txt)
            return pedido;
        }

        public void MarcarEntregado(string pedidoId)
        {
            Pedido pedido = GetById(pedidoId);
            if (pedido == null || pedido.Estado != EstadoPedido.Despachado)
                throw new InvalidOperationException("Solo se pueden entregar pedidos despachados.");
            pedido.Estado = EstadoPedido.Entregado;
            Commit();
        }

        public void Cancelar(string pedidoId)
        {
            Pedido pedido = GetById(pedidoId);
            if (pedido == null || pedido.Estado != EstadoPedido.Pendiente)
                throw new InvalidOperationException("Solo se pueden cancelar pedidos pendientes.");
            pedido.Estado = EstadoPedido.Cancelado;
            Commit();
        }


        //  DISTANCIA DE LOS DOMICILIOS
        // Guarda la distancia (km) de un pedido. Debe ser un numero positivo o cero
        public void RegistrarDistancia(string pedidoId, double distanciaKm)
        {
            Pedido pedido = GetById(pedidoId);
            if (pedido == null)
                throw new InvalidOperationException("No existe el pedido " + pedidoId + ".");
            if (distanciaKm < 0)
                throw new InvalidOperationException("La distancia no puede ser negativa.");

            pedido.DistanciaKm = distanciaKm;
            Commit();
        }

        // Busca si ya se registro la distancia de esa misma direccion en otro pedido
        // el mas reciente Devuelve null si no se conoce
        public double? DistanciaConocida(string direccion, string barrio)
        {
            Pedido masReciente = null;
            foreach (Pedido p in _cache)
            {
                bool mismaDireccion = p.Direccion.Trim().ToLower() == direccion.Trim().ToLower() &&
                                      p.Barrio.Trim().ToLower() == barrio.Trim().ToLower();
                if (mismaDireccion && p.TieneDistancia && (masReciente == null || p.Fecha > masReciente.Fecha))
                    masReciente = p;
            }
            return masReciente == null ? null : masReciente.DistanciaKm;
        }

        //  DATOS DE EJEMPLO
        // Pedidos de ejemplo. No traen distancia: el programa no conoce la ubicacion real de
        // estas direcciones, asi que la distancia se registra desde el formulario de Pedidos
        private void CargarDatosDeEjemplo()
        {
            DateTime hoy = DateTime.Today;
            CrearEjemplo("PD0001", hoy.AddDays(-6).AddHours(9), "Ana Torres", "3001112233", "Cra 12 # 45-10", "Centro", false, EstadoPedido.Entregado, "P007", 2, "P001", 3);
            CrearEjemplo("PD0002", hoy.AddDays(-5).AddHours(15), "Restaurante El Buen Sabor", "3204567890", "Cl 30 # 8-22", "La Floresta", true, EstadoPedido.Entregado, "P001", 10, "P004", 2);
            CrearEjemplo("PD0003", hoy.AddDays(-4).AddHours(10), "Carlos Ramírez", "3176665544", "Av 5 # 20-31", "Santa Fe", false, EstadoPedido.Entregado, "P005", 4, "P010", 6);
            CrearEjemplo("PD0004", hoy.AddDays(-3).AddHours(16), "Panadería La Espiga", "3201112233", "Cra 3 # 7-50", "Bellavista", false, EstadoPedido.Cancelado, "P003", 2, null, 0);
            CrearEjemplo("PD0005", hoy.AddDays(-1).AddHours(9), "María Gómez", "3157654321", "Cl 9 # 14-02", "El Bosque", false, EstadoPedido.Despachado, "P005", 3, "P002", 2);
            CrearEjemplo("PD0006", hoy.AddHours(8), "Tienda Don Pepe", "3012223344", "Cra 20 # 33-15", "Los Pinos", false, EstadoPedido.Pendiente, "P002", 10, "P003", 2);
            CrearEjemplo("PD0007", hoy.AddHours(8.5), "Luis Martínez", "3012345678", "Cl 50 # 23-11", "Los Pinos", false, EstadoPedido.Pendiente, "P006", 2, "P004", 1);
            CrearEjemplo("PD0008", hoy.AddHours(9), "Clínica San Rafael", "3187776655", "Cl 40 # 2-18", "Villa Nueva", true, EstadoPedido.Pendiente, "P010", 12, "P009", 2);
        }

        private void CrearEjemplo(string id, DateTime fecha, string cliente, string telefono, string direccion, string barrio,
                                  bool urgente, EstadoPedido estado, string producto1, int cantidad1, string producto2, int cantidad2)
        {
            RepositoryProducto productos = RepositoryProducto.GetInstance();
            Pedido pedido = new Pedido();
            pedido.Id = id;
            pedido.Fecha = fecha;
            pedido.Cliente = cliente;
            pedido.Telefono = telefono;
            pedido.Direccion = direccion;
            pedido.Barrio = barrio;
            pedido.Urgente = urgente;
            pedido.Estado = estado;
            // Los pedidos de ejemplo que ya salieron se tomaron como domicilios
            if (estado == EstadoPedido.Despachado || estado == EstadoPedido.Entregado)
                pedido.Modalidad = ModalidadEntrega.Domicilio;

            Producto p1 = productos.GetById(producto1);
            if (p1 != null) pedido.AgregarDetalle(p1, cantidad1);
            Producto p2 = producto2 == null ? null : productos.GetById(producto2);
            if (p2 != null) pedido.AgregarDetalle(p2, cantidad2);

            if (pedido.Detalles.Count > 0)
                Add(pedido);
        }
    }
}
