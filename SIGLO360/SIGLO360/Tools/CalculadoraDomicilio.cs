using System;

namespace SIGLO360.Tools
{
    ///
    /// MODELO DE CALCULO MULTIVARIABLE: costo de un domicilio.
    ///
    ///   C(d, w) = c0 + c1*d + c2*d*w
    ///
    ///   d  = distancia del domicilio (km)
    ///   w  = peso total del pedido (kg)
    ///   c0 = costo fijo, c1 = pesos por km, c2 = pesos por km por cada kg
    ///
    /// Derivadas parciales:
    ///   ∂C/∂d = c1 + c2*w   = cuanto sube el costo por cada km adicional (con el mismo peso)
    ///   ∂C/∂w = c2*d        = cuanto sube el costo por cada kg adicional (con la misma distancia)
    ///
    /// El termino c2*d*w hace que las dos variables dependan una de la otra: mientras mas
    /// pesado el pedido, mas caro es cada km; y mientras mas lejos, mas caro es cada kg.
    ///
    public class CalculadoraDomicilio
    {
        public double C0 { get; private set; }   // costo fijo por domicilio
        public double C1 { get; private set; }   // pesos por km
        public double C2 { get; private set; }   // pesos por km por cada kg

        ///Usa las constantes de Configuracion (c0 = 2000, c1 = 100, c2 = 10)
        public CalculadoraDomicilio()
            : this(Configuracion.CostoFijoDomicilio, Configuracion.CostoPorKm, Configuracion.CostoPorKmPorKg)
        {
        }

        public CalculadoraDomicilio(double c0, double c1, double c2)
        {
            C0 = c0;
            C1 = c1;
            C2 = c2;
        }

        ///C(d, w) = c0 + c1*d + c2*d*w
        public double Costo(double distanciaKm, double pesoKg)
        {
            Validar(distanciaKm, pesoKg);
            return C0 + C1 * distanciaKm + C2 * distanciaKm * pesoKg;
        }

        ///∂C/∂d = c1 + c2*w  (se deriva C respecto a d dejando w como constante)
        public double DerivadaDistancia(double pesoKg)
        {
            Validar(0, pesoKg);
            return C1 + C2 * pesoKg;
        }

        ///∂C/∂w = c2*d  (se deriva C respecto a w dejando d como constante)
        public double DerivadaPeso(double distanciaKm)
        {
            Validar(distanciaKm, 0);
            return C2 * distanciaKm;
        }

        ///La distancia y el peso deben ser numeros positivos o cero
        private static void Validar(double distanciaKm, double pesoKg)
        {
            if (double.IsNaN(distanciaKm) || distanciaKm < 0)
                throw new ArgumentException("La distancia debe ser un número positivo o cero.");
            if (double.IsNaN(pesoKg) || pesoKg < 0)
                throw new ArgumentException("El peso debe ser un número positivo o cero.");
        }
    }
}
