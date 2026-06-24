using System;
using System.Collections.Generic;
using System.Text;

namespace CheritableApi_CleanArch_CQRS_JWT.Core.Interfaces
{
    public interface IAllService<T>
    {
        Task<IEnumerable<T>> GetAll();
        Task<T> GetById(int id);
        Task<decimal> GetAmount();
        Task<T> Add(T model);
        T Update(T model);
        T Delete(T model);
    }
}
