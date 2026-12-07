using System;

namespace SIGLO360.Domain
{
    public class Existencia
    {
        public Existencia(Producto producto, int stockFisico, int vencido, int apartado, DateTime? proximoVencimiento)
        {
            Producto = producto;
            StockFisico = stockFisico;
            Vencido = vencido;
            Apartado = apartado;
            ProximoVencimiento = proximoVencimiento;
        }

        public Producto Producto { get; private set; }
        public int StockFisico { get; private set; }               
        public int Vencido { get; private set; }                 
        public int Apartado { get; private set; }                  
        public DateTime? ProximoVencimiento { get; private set; }  

        // Lo que se podria vender si no hubiera pedidos: el stock sin lo vencido
        public int Vendible
        {
            get { return Math.Max(0, StockFisico - Vencido); }
        }

        // Lo que de verdad se puede ofrecer en un pedido nuevo
        public int Disponible
        {
            get { return Math.Max(0, Vendible - Apartado); }
        }

        // Stock bajo: lo DISPONIBLE llego al minimo del catalogo. Se usa lo disponible y no lo
        // fisico: si hay 20 arroces pero 15 estan apartados, en realidad quedan 5
        public bool StockBajo
        {
            get { return Disponible <= Producto.StockMinimo; }
        }

        public bool EstaVencido
        {
            get { return Lote.FechaVencida(ProximoVencimiento); }
        }

        public bool PorVencer
        {
            get { return Lote.FechaPorVencer(ProximoVencimiento); }
        }

        public bool AlertaVencimiento
        {
            get { return EstaVencido || PorVencer; }
        }

        public string TextoVencimiento
        {
            get { return Lote.TextoDeVencimiento(ProximoVencimiento); }
        }

        // Agotado: no hay nada en bodega. Sin disponible: hay unidades, pero todas estan
        // apartadas o vencidas. Stock bajo: quedan pocas para vender. Disponible: todo bien.
        public string Estado
        {
            get
            {
                if (StockFisico == 0) return "Agotado";
                if (Disponible == 0) return "Sin disponible";
                if (StockBajo) return "Stock bajo";
                return "Disponible";
            }
        }

        // Valor (a precio de venta) de las unidades en bodega
        public decimal ValorInventario
        {
            get { return Producto.Precio * StockFisico; }
        }
    }
}
