using System.Collections.Generic;

namespace HandsOnLab.DAL
{
    public interface ICrud<T>
    {
        T Create(T item);
        T GetById(int id);
        IEnumerable<T> GetAll();
        T Update(T item);
        void Delete(int id);
    }
}
