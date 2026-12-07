using System.Collections.Generic;
using SIGLO360.Domain;

namespace SIGLO360.Infraestructure
{
    // Arma el inventario juntando tres repositorios: el producto (catalogo), sus lotes
    // (unidades en bodega, vencidas y proxima fecha) y los pedidos pendientes (unidades apartadas)
    // No guarda nada: solo consulta. Es static porque no tiene datos propios
    public static class ConsultaInventario
    {
        // Existencia de un producto: en bodega, vencido, apartado y disponible
        public static Existencia De(Producto producto)
        {
            RepositoryLote lotes = RepositoryLote.GetInstance();
            return new Existencia(producto,
                                  lotes.StockDe(producto.Id),
                                  lotes.UnidadesVencidas(producto.Id),
                                  RepositoryPedido.GetInstance().StockReservado(producto.Id),
                                  lotes.ProximoVencimiento(producto.Id));
        }

        // Existencias de todos los productos del catalogo, ordenadas por codigo
        public static List<Existencia> Todas()
        {
            List<Existencia> resultado = new List<Existencia>();
            foreach (Producto p in RepositoryProducto.GetInstance().GetAll())
                resultado.Add(De(p));
            resultado.Sort((a, b) => string.Compare(a.Producto.Id, b.Producto.Id, System.StringComparison.Ordinal));
            return resultado;
        }

        // Cuantos productos estan en stock bajo (para la barra de estado)
        public static int ContarStockBajo()
        {
            int total = 0;
            foreach (Existencia ex in Todas())
            {
                if (ex.StockBajo)
                    total++;
            }
            return total;
        }

        // Cuantos productos tienen un lote vencido o por vencer (para la barra de estado)
        public static int ContarVencidosOPorVencer()
        {
            int total = 0;
            foreach (Existencia ex in Todas())
            {
                if (ex.AlertaVencimiento)
                    total++;
            }
            return total;
        }
    }
}
