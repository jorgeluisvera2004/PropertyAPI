using PropertyAPI.Models;

namespace PropertyAPI.Repositories
{
    public interface IOwnerRepository
    {
        Task<Owner?> GetOwnerByIdAsync(string id);
        Task<List<Owner>> GetOwnersByIdsAsync(List<string> ids);
    }
}