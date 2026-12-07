using System;
using System.Collections.Generic;
using SIGLO360.Domain;
using SIGLO360.EstructurasDatos;
using SIGLO360.Tools;

namespace SIGLO360.Infraestructure
{
    public class RepositoryLote : Repository<Lote, string>
    {
        private static RepositoryLote instance;

        public static RepositoryLote GetInstance()
        {
            if (instance == null)
                instance = new RepositoryLote();
            return instance;
        }

        private RepositoryLote() : base(Configuracion.ArchivoLotes)
        {
            RepositoryProducto productos = RepositoryProducto.GetInstance();
            bool huboCambios = false;

            // Instalacion nueva: los productos de ejemplo reciben sus lotes de ejemplo
            if (_store.ArchivoNuevo && productos.EsInstalacionNueva)
            {
                CrearLotesDeEjemplo();
                huboCambios = true;
            }

            // Datos de una version anterior: se pasan a lotes sin perder nada
            if (MigrarVersionAnterior(productos))
                huboCambios = true;

            if (huboCambios)
                Commit();

            // productos.txt se reescribe con el formato nuevo (sin stock ni fechas),
            // DESPUES de guardar los lotes para no perder el stock que traia
            if (productos.TieneFormatoAnterior)
                productos.Commit();
        }

        public string GenerarCodigo()
        {
            List<string> codigos = new List<string>();
            foreach (Lote l in _cache)
                codigos.Add(l.Id);
            return Tool.SiguienteCodigo(codigos, "L", 4);
        }

        //  CONSULTAS

        // Lotes con unidades de un producto, del que vence primero al ultimo
        public List<Lote> LotesDe(string productoId)
        {
            List<Lote> resultado = new List<Lote>();
            foreach (Lote l in _cache)
            {
                if (l.ProductoId == productoId && l.Cantidad > 0)
                    resultado.Add(l);
            }
            resultado.Sort(CompararPorVencimiento);
            return resultado;
        }

        // Unidades en bodega de un producto: la suma de sus lotes
        public int StockDe(string productoId)
        {
            int total = 0;
            foreach (Lote l in _cache)
            {
                if (l.ProductoId == productoId)
                    total = total + l.Cantidad;
            }
            return total;
        }

        // Unidades de lotes ya vencidos (no se pueden vender)
        public int UnidadesVencidas(string productoId)
        {
            int vencidas = 0;
            foreach (Lote l in _cache)
            {
                if (l.ProductoId == productoId && l.Cantidad > 0 && l.EstaVencido)
                    vencidas = vencidas + l.Cantidad;
            }
            return vencidas;
        }

        // Unidades que se pueden vender: las de los lotes que no han vencido
        public int UnidadesVendibles(string productoId)
        {
            return StockDe(productoId) - UnidadesVencidas(productoId);
        }

        // Fecha del lote con unidades que vence primero (null si ninguno tiene fecha)
        public DateTime? ProximoVencimiento(string productoId)
        {
            DateTime? primera = null;
            foreach (Lote l in _cache)
            {
                if (l.ProductoId != productoId || l.Cantidad <= 0 || !l.FechaVencimiento.HasValue)
                    continue;
                if (!primera.HasValue || l.FechaVencimiento.Value < primera.Value)
                    primera = l.FechaVencimiento.Value;
            }
            return primera;
        }

        //  OPERACIONES (cambian la memoria; quien llama hace Commit)

        // Entrada de mercancia: crea un lote nuevo con sus unidades y su fecha
        public Lote RegistrarEntrada(Producto producto, int cantidad, DateTime? fechaVencimiento)
        {
            if (producto == null)
                throw new ArgumentNullException("producto");
            if (cantidad <= 0)
                throw new InvalidOperationException("La cantidad que llega debe ser mayor que cero.");
            if (fechaVencimiento.HasValue && fechaVencimiento.Value.Date < DateTime.Today)
                throw new InvalidOperationException("No se puede ingresar mercancía que ya está vencida.");

            Lote lote = new Lote(GenerarCodigo(), producto.Id, cantidad, fechaVencimiento, DateTime.Today);
            Add(lote);
            return lote;
        }


        // Despacho: descuenta unidades empezando por el lote que vence primero (FEFO)
        // Los lotes vencidos no se venden. Los lotes se sacan de una cola de prioridad
        // ordenada por fecha de vencimiento
        public void Descontar(Producto producto, int cantidad)
        {
            if (cantidad <= 0)
                return;
            int vendibles = UnidadesVendibles(producto.Id);
            if (vendibles < cantidad)
                throw new InvalidOperationException("De " + producto.Nombre + " solo hay " + vendibles +
                                                    " unidades vigentes y se piden " + cantidad + ".");

            ColaPrioridad<Lote> cola = new ColaPrioridad<Lote>(CompararPorVencimiento);
            foreach (Lote l in _cache)
            {
                if (l.ProductoId == producto.Id && l.Cantidad > 0 && !l.EstaVencido)
                    cola.Encolar(l);
            }

            int falta = cantidad;
            while (falta > 0 && !cola.EstaVacia)
            {
                Lote lote = cola.Desencolar();               
                int tomar = Math.Min(lote.Cantidad, falta);
                lote.Cantidad = lote.Cantidad - tomar;
                falta = falta - tomar;
            }
        }

        // Retira un lote completo (por ejemplo, porque se vencio) Devuelve las unidades retiradas
        public int DarDeBaja(Producto producto, string loteId)
        {
            Lote lote = GetById(loteId);
            if (lote == null || lote.ProductoId != producto.Id || lote.Cantidad <= 0)
                throw new InvalidOperationException("El lote " + loteId + " no tiene unidades de " + producto.Nombre + ".");

            int retiradas = lote.Cantidad;
            lote.Cantidad = 0;
            return retiradas;
        }

        // Al eliminar un producto se eliminan tambien sus lotes
        public void EliminarDeProducto(string productoId)
        {
            _cache.RemoveAll(l => l.ProductoId == productoId);
        }

        //  MIGRACION Y DATOS DE EJEMPLO

        // Si productos.txt venia con el formato anterior (con columna de stock):
        //  - Un producto SIN lotes recibe un lote con el stock y la
        //    fecha que tenia. Si ya tenia lotes se respetan sus lotes.
        // Ademas vacia los lotes de productos que ya no existen. Devuelve true si cambio algo.
        private bool MigrarVersionAnterior(RepositoryProducto productos)
        {
            bool cambio = false;
            foreach (Producto p in productos.GetAll())
            {
                if (!p.FormatoAnterior || p.StockAnterior <= 0)
                    continue;

                bool tieneLotes = false;
                foreach (Lote l in _cache)
                {
                    if (l.ProductoId == p.Id)
                    {
                        tieneLotes = true;
                        break;
                    }
                }
                if (!tieneLotes)
                {
                    Add(new Lote(GenerarCodigo(), p.Id, p.StockAnterior, p.VencimientoAnterior, DateTime.Today));
                    cambio = true;
                }
            }

            foreach (Lote l in _cache)
            {
                if (l.Cantidad > 0 && productos.GetById(l.ProductoId) == null)
                {
                    l.Cantidad = 0;
                    cambio = true;
                }
            }
            return cambio;
        }

        // Solo en una instalacion nueva: un lote por producto, y tres productos con dos lotes
        // de fechas distintas (uno de ellos ya vencido) para que se vea como funciona
        // Las fechas se cuentan desde hoy
        private void CrearLotesDeEjemplo()
        {
            DateTime hoy = DateTime.Today;
            // Leche: 20 por vencer y 15 que llegaron ayer
            Add(new Lote("L0001", "P001", 20, hoy.AddDays(6), hoy.AddDays(-8)));
            Add(new Lote("L0002", "P001", 15, hoy.AddDays(16), hoy.AddDays(-1)));
            // Pan tajado
            Add(new Lote("L0003", "P007", 10, hoy.AddDays(3), hoy.AddDays(-2)));
            Add(new Lote("L0004", "P007", 12, hoy.AddDays(5), hoy));
            // Queso: un lote ya vencido y uno vigente
            Add(new Lote("L0005", "P011", 4, hoy.AddDays(-2), hoy.AddDays(-20)));
            Add(new Lote("L0006", "P011", 5, hoy.AddDays(10), hoy.AddDays(-3)));
            // El resto: un lote cada uno
            Add(new Lote("L0007", "P002", 60, hoy.AddDays(240), hoy.AddDays(-5)));
            Add(new Lote("L0008", "P003", 8, hoy.AddDays(300), hoy.AddDays(-5)));
            Add(new Lote("L0009", "P004", 14, hoy.AddDays(12), hoy.AddDays(-2)));
            Add(new Lote("L0010", "P005", 48, hoy.AddDays(150), hoy.AddDays(-5)));
            Add(new Lote("L0011", "P006", 5, hoy.AddDays(720), hoy.AddDays(-5)));
            Add(new Lote("L0012", "P008", 18, hoy.AddDays(200), hoy.AddDays(-5)));
            Add(new Lote("L0013", "P009", 25, hoy.AddDays(540), hoy.AddDays(-5)));
            Add(new Lote("L0014", "P010", 90, hoy.AddDays(365), hoy.AddDays(-5)));
            Add(new Lote("L0015", "P012", 40, hoy.AddDays(900), hoy.AddDays(-5)));
        }

        // Orden FEFO: primero el que vence antes y los que no vencen van al final
        // si vencen el mismo dia, primero el que llego antes
        private static int CompararPorVencimiento(Lote a, Lote b)
        {
            if (a.FechaVencimiento.HasValue && b.FechaVencimiento.HasValue)
            {
                int porFecha = a.FechaVencimiento.Value.CompareTo(b.FechaVencimiento.Value);
                if (porFecha != 0)
                    return porFecha;
            }
            else if (a.FechaVencimiento.HasValue)
            {
                return -1;
            }
            else if (b.FechaVencimiento.HasValue)
            {
                return 1;
            }
            return a.FechaIngreso.CompareTo(b.FechaIngreso);
        }
    }
}
