using PropertyAPI.DTOs;

namespace PropertyAPI.Services
{
    public interface IPropertyService
    {
        Task<PagedResponse<PropertyDetailResponse>> GetPropertiesAsync(PropertyFilterRequest filter);
        Task<PropertyDetailResponse?> GetPropertyDetailAsync(string id);
    }
}