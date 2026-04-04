using CharitableApi_Simple.Models;

namespace CharitableApi_Simple.Services
{
    public interface IMemberService
    {
        Task<IEnumerable<Member>> GetAll();
        Task<Member> GetById(int id);
        Task<Member> Add(Member member);
        Member Update(Member member);
        Member Delete(Member member);
    }
}
