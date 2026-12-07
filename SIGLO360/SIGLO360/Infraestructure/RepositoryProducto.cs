using System;
using System.Collections.Generic;
using SIGLO360.Domain;
using SIGLO360.Tools;

namespace SIGLO360.Infraestructure
{
    // Repositorio de productos hereda el CRUD del repositorio generico y agrega
    // consultas propias del minimercado. Es SINGLETON: hay una sola instancia en todo
    // el programa, asi todos los formularios trabajan sobre la misma lista
    public class RepositoryProducto : Repository<Producto, string>
    {
        private static RepositoryProducto instance;

        public static RepositoryProducto GetInstance()
        {
            if (instance == null)
                instance = new RepositoryProducto();
            return instance;
        }

        // true si el programa se abrio por primera vez (productos de ejemplo recien creados)
        public bool EsInstalacionNueva { get; private set; }

        // RepositoryLote pasa ese stock a lotes y luego reescribe el archivo con el formato nuevo
        public bool TieneFormatoAnterior
        {
            get
            {
                foreach (Producto p in _cache)
                {
                    if (p.FormatoAnterior)
                        return true;
                }
                return false;
            }
        }

        private RepositoryProducto() : base(Configuracion.ArchivoProductos)
        {
            // Primera ejecucion: el archivo no existia, se cargan productos de ejemplo
            if (_store.ArchivoNuevo)
            {
                EsInstalacionNueva = true;
                CargarDatosDeEjemplo();
                Commit();
            }
        }

        public string GenerarCodigo()
        {
            List<string> codigos = new List<string>();
            foreach (Producto p in _cache)
                codigos.Add(p.Id);
            return Tool.SiguienteCodigo(codigos, "P", 3);
        }

        public List<string> Categorias()
        {
            List<string> categorias = new List<string>();
            foreach (Producto p in _cache)
                Tool.AgregarSinRepetir(categorias, p.Categoria);
            categorias.Sort();
            return categorias;
        }

        public List<string> Zonas()
        {
            List<string> zonas = new List<string>();
            foreach (Producto p in _cache)
                Tool.AgregarSinRepetir(zonas, p.Zona);
            zonas.Sort();
            return zonas;
        }

        private void CargarDatosDeEjemplo()
        {
            // Id, nombre, categoria, precio, stock minimo, zona, largo, ancho, alto (cm),
            // peso de una unidad en kg (aproximado segun el empaque; se puede corregir en el formulario)
            Add(new Producto("P001", "Leche Entera 1L", "Lácteos", 4200, 10, "Refrigerados", 7, 7, 24, 1.0));
            Add(new Producto("P002", "Arroz 1kg", "Granos", 3800, 20, "Despensa", 10, 6, 18, 1.0));
            Add(new Producto("P003", "Aceite Vegetal 1L", "Despensa", 11500, 12, "Despensa", 9, 9, 26, 0.92));
            Add(new Producto("P004", "Huevos x30", "Frescos", 16000, 15, "Refrigerados", 30, 30, 8, 1.8));
            Add(new Producto("P005", "Gaseosa 1.5L", "Bebidas", 5600, 24, "Bebidas", 10, 10, 31, 1.5));
            Add(new Producto("P006", "Papel Higiénico x4", "Aseo", 7900, 10, "Aseo", 22, 11, 11, 0.4));
            Add(new Producto("P007", "Pan Tajado", "Panadería", 5200, 8, "Panadería", 25, 11, 12, 0.6));
            Add(new Producto("P008", "Café Molido 500g", "Despensa", 18900, 6, "Despensa", 12, 7, 20, 0.5));
            Add(new Producto("P009", "Detergente en Polvo 1kg", "Aseo", 9800, 8, "Aseo", 18, 6, 25, 1.0));
            Add(new Producto("P010", "Agua sin Gas 600ml", "Bebidas", 1800, 30, "Bebidas", 6.5, 6.5, 22, 0.6));
            Add(new Producto("P011", "Queso Campesino 500g", "Lácteos", 12500, 10, "Refrigerados", 14, 10, 6, 0.5));
            Add(new Producto("P012", "Atún en Lata 170g", "Enlatados", 6900, 15, "Despensa", 8.5, 8.5, 4, 0.17));
        }
    }
}
