using PropertyAPI.Models;

namespace PropertyAPI.Repositories
{
    public interface IPropertyImageRepository
    {
        Task<List<PropertyImage>> GetImagesByPropertyIdAsync(string propertyId);
        Task<List<PropertyImage>> GetImagesByPropertyIdsAsync(List<string> propertyIds);
        Task<PropertyImage> CreateImageAsync(PropertyImage image);
        Task<bool> UpdateImageAsync(string id, PropertyImage image);
        Task<bool> DeleteImageAsync(string id);
        Task<bool> DisableImageAsync(string id);
    }
}