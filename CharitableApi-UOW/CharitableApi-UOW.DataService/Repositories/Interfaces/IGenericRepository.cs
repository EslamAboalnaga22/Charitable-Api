using System;
using System.Collections.Generic;
using System.Text;

namespace CharitableApi_UOW.DataService.Repositories.Interfaces
{
    public interface IGenericRepository<T>
    {
        Task<IEnumerable<T>> All();
        Task<T?> GetById(int id);
        Task<bool> Add(T entity);
        bool Update(T entity);
        bool Delete(T entity);
    }
}
