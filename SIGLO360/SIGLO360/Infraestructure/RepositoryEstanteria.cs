using System.Collections.Generic;
using SIGLO360.Domain;
using SIGLO360.Tools;

namespace SIGLO360.Infraestructure
{
    // Repositorio de estanterias (Singleton, igual que el de productos)
    public class RepositoryEstanteria : Repository<Estanteria, string>
    {
        private static RepositoryEstanteria instance;

        public static RepositoryEstanteria GetInstance()
        {
            if (instance == null)
                instance = new RepositoryEstanteria();
            return instance;
        }

        private RepositoryEstanteria() : base(Configuracion.ArchivoEstanterias)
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
            foreach (Estanteria e in _cache)
                codigos.Add(e.Id);
            return Tool.SiguienteCodigo(codigos, "E", 2);
        }

        public List<string> Zonas()
        {
            List<string> zonas = new List<string>();
            foreach (Estanteria e in _cache)
                Tool.AgregarSinRepetir(zonas, e.Zona);
            zonas.Sort();
            return zonas;
        }

        // Suma de la capacidad de todas las estanterias de una zona (cm³)
        public double CapacidadDeZona(string zona)
        {
            double total = 0;
            foreach (Estanteria e in _cache)
            {
                if (e.Zona == zona)
                    total = total + e.CapacidadCm3;
            }
            return total;
        }

        private void CargarDatosDeEjemplo()
        {
            // Id, nombre, zona, largo, profundidad, alto de cada nivel (cm), niveles
            Add(new Estanteria("E01", "Nevera vertical N1", "Refrigerados", 60, 50, 30, 4));
            Add(new Estanteria("E02", "Góndola G1", "Despensa", 100, 40, 30, 4));
            Add(new Estanteria("E03", "Rack de bebidas B1", "Bebidas", 60, 40, 35, 3));
            Add(new Estanteria("E04", "Estante de aseo A1", "Aseo", 60, 40, 30, 3));
            Add(new Estanteria("E05", "Vitrina de panadería V1", "Panadería", 60, 40, 30, 2));
        }
    }
}
