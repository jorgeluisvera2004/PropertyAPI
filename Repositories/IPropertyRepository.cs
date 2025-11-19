using PropertyAPI.Models;
using PropertyAPI.DTOs;

namespace PropertyAPI.Repositories
{
    public interface IPropertyRepository
    {
        Task<PagedResponse<Property>> GetPropertiesAsync(PropertyFilterRequest filter);
        Task<Property?> GetPropertyByIdAsync(string id);
        Task<Property> CreatePropertyAsync(Property property);
        Task<Property?> UpdatePropertyAsync(string id, Property property);
        Task<bool> DeletePropertyAsync(string id);
    }
}