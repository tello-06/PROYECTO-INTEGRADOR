using System;
using System.Globalization;
using SIGLO360.Contracts;

namespace SIGLO360.Domain
{
    /// Estanteria (mueble) de una zona de la tienda. Cada nivel mide Largo x Profundidad x AltoNivel.
    /// Se guarda en Datos\estanterias.txt:  Id;Nombre;Zona;Largo;Profundidad;AltoNivel;Niveles
    public class Estanteria : IEntity<string>, ISerialize
    {
        public string Id { get; set; }
        public string Nombre { get; set; }
        public string Zona { get; set; }
        public double LargoCm { get; set; }
        public double ProfundidadCm { get; set; }
        public double AltoNivelCm { get; set; }
        public int Niveles { get; set; }

        public Estanteria()
        {
            Id = string.Empty;
            Nombre = string.Empty;
            Zona = string.Empty;
            Niveles = 1;
        }

        public Estanteria(string id, string nombre, string zona, double largo, double profundidad, double altoNivel, int niveles)
        {
            Id = id;
            Nombre = nombre;
            Zona = zona;
            LargoCm = largo;
            ProfundidadCm = profundidad;
            AltoNivelCm = altoNivel;
            Niveles = niveles;
        }

        // Volumen total = Largo x Profundidad x Alto de nivel x Niveles
        public double CapacidadCm3
        {
            get { return LargoCm * ProfundidadCm * AltoNivelCm * Niveles; }
        }

        public double CapacidadLitros
        {
            get { return CapacidadCm3 / 1000.0; }
        }

        public string Serialize()
        {
            CultureInfo inv = CultureInfo.InvariantCulture;
            return Id + ";" + Nombre + ";" + Zona + ";" + LargoCm.ToString(inv) + ";" +
                   ProfundidadCm.ToString(inv) + ";" + AltoNivelCm.ToString(inv) + ";" + Niveles;
        }

        public void Deserialize(string textCsv)
        {
            string[] partes = textCsv.Split(';');
            if (partes.Length != 7)
                throw new FormatException("Línea de estantería inválida: " + textCsv);

            CultureInfo inv = CultureInfo.InvariantCulture;
            Id = partes[0];
            Nombre = partes[1];
            Zona = partes[2];
            LargoCm = double.Parse(partes[3], inv);
            ProfundidadCm = double.Parse(partes[4], inv);
            AltoNivelCm = double.Parse(partes[5], inv);
            Niveles = int.Parse(partes[6]);
        }

        public override string ToString()
        {
            return Id + " - " + Nombre + " (" + Zona + ")";
        }
    }
}
