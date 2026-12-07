using System;
using System.Collections.Generic;
using System.Linq;
using SIGLO360.Contracts;
using SIGLO360.Persistence;

namespace SIGLO360.Infraestructure
{
    // Repositorio GENERICO: guarda los objetos en una lista en memoria (_cache)
    // y usa el DataStore para cargarlos del archivo y para guardarlos (Commit)
    // Los repositorios de Producto, Estanteria y Pedido heredan de esta clase
    public class Repository<T, E> : IRepository<T, E>, IUnidOfWork where T : class, IEntity<E>, ISerialize, new()
    {
        protected List<T> _cache;
        protected DataStore<T> _store;

        public Repository(string path)
        {
            _store = new DataStore<T>(path);
            _cache = _store.LoadAll().ToList();
        }

        // IRepository

        public void Add(T entity)
        {
            if (Exist(entity.Id))
                throw new InvalidOperationException("Ya existe un registro con el código " + entity.Id);
            _cache.Add(entity);
        }

        public void Delete(E id)
        {
            _cache.Remove(GetById(id));
        }

        public T GetById(E id)
        {
            return _cache.FirstOrDefault(d => d.Id.Equals(id));
        }

        public IEnumerable<T> GetAll()
        {
            return _cache;
        }

        public void Update(T entity)
        {
            int index = _cache.FindIndex(d => d.Id.Equals(entity.Id));
            if (index == -1)
                throw new InvalidOperationException("No existe el registro " + entity.Id);
            _cache[index] = entity;
        }

        public bool Exist(E id)
        {
            return _cache.Exists(d => d.Id.Equals(id));
        }

        public int Count
        {
            get { return _cache.Count; }
        }

        // IUnidOfWork

        public void Commit()
        {
            _store.SaveAll(_cache);
        }

        // Olvida los cambios que no se guardaron y vuelve a leer el archivo
        public void DescartarCambios()
        {
            _cache = _store.LoadAll().ToList();
        }
    }
}
