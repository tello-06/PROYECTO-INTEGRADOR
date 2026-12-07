using System;
using System.Collections.Generic;
using SIGLO360.Domain;

namespace SIGLO360.Tools
{
    /// Calculos de espacio en las estanterias.
    public static class CalculoCapacidad
    {
        /// ¿Cuantas cajas de un producto caben en una estanteria?
        /// Se prueban las 6 formas de acomodar la caja (largo, ancho y alto en distinto orden)
        /// y en cada una:  unidades = piso(L/x) · piso(P/y) · piso(H/z) · niveles.
        /// Se devuelve la mejor.
        public static int UnidadesQueCaben(Producto producto, Estanteria estanteria, out string acomodo)
        {
            double[] caja = { producto.LargoCm, producto.AnchoCm, producto.AltoCm };
            int[,] ordenes = { { 0, 1, 2 }, { 0, 2, 1 }, { 1, 0, 2 }, { 1, 2, 0 }, { 2, 0, 1 }, { 2, 1, 0 } };

            int mejor = 0;
            acomodo = "no cabe";

            for (int i = 0; i < 6; i++)
            {
                double x = caja[ordenes[i, 0]];
                double y = caja[ordenes[i, 1]];
                double z = caja[ordenes[i, 2]];
                if (x <= 0 || y <= 0 || z <= 0)
                    continue;

                int aLoLargo = (int)Math.Floor(estanteria.LargoCm / x);
                int aLoFondo = (int)Math.Floor(estanteria.ProfundidadCm / y);
                int apiladas = (int)Math.Floor(estanteria.AltoNivelCm / z);
                int porNivel = aLoLargo * aLoFondo * apiladas;

                if (porNivel * estanteria.Niveles > mejor)
                {
                    mejor = porNivel * estanteria.Niveles;
                    acomodo = aLoLargo + " × " + aLoFondo + " × " + apiladas + " por nivel (caja de " + x + " × " + y + " × " + z + " cm)";
                }
            }
            return mejor;
        }


        /// Porcentaje ocupado de una zona = volumen de las unidades en bodega de sus productos
        /// capacidad de sus estanterias, Las unidades salen del inventario (existencias)
        public static double PorcentajeOcupacion(string zona, IEnumerable<Existencia> existencias, double capacidadZonaCm3)
        {
            double ocupado = 0;
            foreach (Existencia ex in existencias)
            {
                if (ex.Producto.Zona == zona)
                    ocupado = ocupado + ex.Producto.VolumenCm3 * ex.StockFisico;
            }

            if (capacidadZonaCm3 <= 0)
                return 0;
            return ocupado / capacidadZonaCm3 * 100.0;
        }
    }
}
