using System.Collections.Generic;

namespace SIGLO360.Contracts
{
    // Quien sabe leer y escribir la lista completa en un archivo.
    public interface IDataStore<T>
    {
        IEnumerable<T> LoadAll();
        void SaveAll(IEnumerable<T> list);
    }
}
