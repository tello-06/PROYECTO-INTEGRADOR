namespace SIGLO360.Contracts
{
    // Toda clase que se guarde en un repositorio debe tener un Id unico.
    // TId es el tipo del Id (en SIGLO 360 usamos string: "P001", "E01", "PD0001").
    public interface IEntity<TId>
    {
        TId Id { get; }
    }
}
