using System.Collections.Generic;

namespace Final_Inventario.Data
{
    public interface IRepositorio<T>
    {
        List<T> GetAll();
        T GetById(int id);
        void Add(T entity);
        void Update(T entity);
        void Delete(int id);
    }
}
