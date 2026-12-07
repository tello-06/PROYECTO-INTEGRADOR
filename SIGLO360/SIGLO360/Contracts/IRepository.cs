using System.Collections.Generic;

namespace SIGLO360.Contracts
{
    // Operaciones basicas (CRUD) que debe tener cualquier repositorio.
    // T = la entidad (Producto, Estanteria, Pedido) y E = el tipo de su Id.
    public interface IRepository<T, E> where T : class, IEntity<E>
    {
        void Add(T entity);         
        void Update(T entity);     
        void Delete(E id);          
        bool Exist(E id);           
        T GetById(E id);         
        IEnumerable<T> GetAll();    
    }
}
