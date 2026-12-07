using System;
using System.Globalization;
using SIGLO360.Contracts;

namespace SIGLO360.Domain
{
    public class Producto : IEntity<string>, ISerialize
    {
        public string Id { get; set; }
        public string Nombre { get; set; }
        public string Categoria { get; set; }
        public decimal Precio { get; set; }
        public int StockMinimo { get; set; }      
        public string Zona { get; set; }         
        public double LargoCm { get; set; }       
        public double AnchoCm { get; set; }
        public double AltoCm { get; set; }
        public double PesoKg { get; set; }       

        // RepositoryLote los usa UNA vez para crear el lote del producto (si no tenia lotes).
        // No se guardan: al volver a escribir el archivo ya sale con el formato nuevo.

        //true si esta linea se leyo con el formato de una version anterior
        public bool FormatoAnterior { get; private set; }
        public int StockAnterior { get; private set; }
        public DateTime? VencimientoAnterior { get; private set; }

        // Constructor vacio: lo usa el DataStore para crear el objeto antes de llenarlo
        public Producto()
        {
            Id = string.Empty;
            Nombre = string.Empty;
            Categoria = string.Empty;
            Zona = string.Empty;
        }

        public Producto(string id, string nombre, string categoria, decimal precio, int stockMinimo,
                        string zona, double largo, double ancho, double alto, double pesoKg)
        {
            Id = id;
            Nombre = nombre;
            Categoria = categoria;
            Precio = precio;
            StockMinimo = stockMinimo;
            Zona = zona;
            LargoCm = largo;
            AnchoCm = ancho;
            AltoCm = alto;
            PesoKg = pesoKg;
        }

        // Propiedades calculadas (no se guardan en el archivo)

        public double VolumenCm3
        {
            get { return LargoCm * AnchoCm * AltoCm; }
        }

        // ISerialize
        public string Serialize()
        {
            CultureInfo inv = CultureInfo.InvariantCulture;   // "12.5" se guarda igual en cualquier PC
            return Id + ";" + Nombre + ";" + Categoria + ";" + Precio.ToString(inv) + ";" +
                   StockMinimo + ";" + Zona + ";" +
                   LargoCm.ToString(inv) + ";" + AnchoCm.ToString(inv) + ";" + AltoCm.ToString(inv) + ";" +
                   PesoKg.ToString(inv);
        }

        // Lee una linea de productos.txt.
        // Id;Nombre;Categoria;Precio;Stock;StockMinimo;Zona;Largo;Ancho;Alto;VentasMes[;PesoKg][;FechaVencimiento]
        // El stock y la fecha se guardan aparte (StockAnterior, VencimientoAnterior) para la migracion.
        public void Deserialize(string textCsv)
        {
            string[] partes = textCsv.Split(';');
            CultureInfo inv = CultureInfo.InvariantCulture;

            if (partes.Length == 10)
            {
                Id = partes[0];
                Nombre = partes[1];
                Categoria = partes[2];
                Precio = decimal.Parse(partes[3], inv);
                StockMinimo = int.Parse(partes[4]);
                Zona = partes[5];
                LargoCm = double.Parse(partes[6], inv);
                AnchoCm = double.Parse(partes[7], inv);
                AltoCm = double.Parse(partes[8], inv);
                PesoKg = double.Parse(partes[9], inv);
                FormatoAnterior = false;
                return;
            }

            if (partes.Length < 11 || partes.Length > 13)
                throw new FormatException("Línea de producto inválida: " + textCsv);

            Id = partes[0];
            Nombre = partes[1];
            Categoria = partes[2];
            Precio = decimal.Parse(partes[3], inv);
            StockAnterior = int.Parse(partes[4]);
            StockMinimo = int.Parse(partes[5]);
            Zona = partes[6];
            LargoCm = double.Parse(partes[7], inv);
            AnchoCm = double.Parse(partes[8], inv);
            AltoCm = double.Parse(partes[9], inv);
            PesoKg = partes.Length >= 12 ? double.Parse(partes[11], inv) : 0;
            VencimientoAnterior = null;
            if (partes.Length == 13 && partes[12] != string.Empty)
                VencimientoAnterior = DateTime.ParseExact(partes[12], "yyyy-MM-dd", inv);
            FormatoAnterior = true;
        }

        public override string ToString()
        {
            return Id + " - " + Nombre;
        }
    }
}
