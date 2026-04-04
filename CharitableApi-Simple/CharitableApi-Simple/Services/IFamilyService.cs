using CharitableApi_Simple.Models;

namespace CharitableApi_Simple.Services
{
    public interface IFamilyService
    {
        Task<IEnumerable<Family>> GetAll();
        Task<Family> GetById(int id);
        Task<Family> Add(Family family);
        Family Update(Family family);
        Family Delete(Family family);
    }
}
