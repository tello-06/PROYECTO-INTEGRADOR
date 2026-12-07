namespace SIGLO360.Contracts
{
    // Los cambios se hacen primero en memoria (en la lista del repositorio)
    // y Commit los escribe en el archivo de una sola vez.
    public interface IUnidOfWork
    {
        void Commit();
    }
}
