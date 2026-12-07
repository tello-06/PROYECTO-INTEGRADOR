namespace SIGLO360.Contracts
{
    // Convierte un objeto en una linea de texto (para guardarlo en el archivo)
    // y una linea de texto en un objeto (al leer el archivo).
    public interface ISerialize
    {
        string Serialize();
        void Deserialize(string textCsv);
    }
}
