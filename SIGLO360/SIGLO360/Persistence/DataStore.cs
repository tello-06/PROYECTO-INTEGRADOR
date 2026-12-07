using System.Collections.Generic;
using System.IO;
using System.Text;
using SIGLO360.Contracts;

namespace SIGLO360.Persistence
{
    //Lee y escribe una lista de objetos en un archivo de texto (una linea por objeto).
    // Funciona para cualquier clase que implemente ISerialize y tenga constructor vacio (new()).
    public class DataStore<T> : IDataStore<T> where T : class, ISerialize, new()
    {
        private string _path;

        //True si el archivo no existia y se acaba de crear (primera ejecucion)
        public bool ArchivoNuevo { get; private set; }

        public DataStore(string path)
        {
            _path = path;

            // Si el archivo no existe se crea vacio (asi la primera ejecucion no falla)
            if (!File.Exists(_path))
            {
                File.Create(_path).Close();
                ArchivoNuevo = true;
            }
        }

        public IEnumerable<T> LoadAll()
        {
            List<T> list = new List<T>();

            using (StreamReader sr = new StreamReader(_path, Encoding.UTF8))
            {
                while (!sr.EndOfStream)
                {
                    string line = sr.ReadLine();

                    if (string.IsNullOrWhiteSpace(line))
                        continue;

                    T item = new T();        // objeto vacio...
                    item.Deserialize(line);  // ...que se llena con los datos de la linea
                    list.Add(item);
                }
            }
            return list;
        }

        public void SaveAll(IEnumerable<T> list)
        {
            StringBuilder sb = new StringBuilder();

            foreach (T item in list)
                sb.AppendLine(item.Serialize());

            using (StreamWriter sw = new StreamWriter(_path, false, Encoding.UTF8))
            {
                sw.Write(sb.ToString());
            }
        }
    }
}
