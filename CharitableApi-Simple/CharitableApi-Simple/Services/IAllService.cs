using CharitableApi_Simple.Models;

namespace CharitableApi_Simple.Services
{
    public interface IAllService<T>
    {
        Task<IEnumerable<T>> GetAll();
        Task<T> GetById(int id);
        Task<T> Add(T model);
        T Update(T model);
        T Delete(T model);
    }
}
