using PropertyAPI.Models;

namespace PropertyAPI.Repositories
{
    public interface IPropertyTraceRepository
    {
        Task<List<PropertyTrace>> GetTracesByPropertyIdAsync(string propertyId);
        Task<List<PropertyTrace>> GetTracesByPropertyIdsAsync(List<string> propertyIds);
        Task<PropertyTrace> CreateTraceAsync(PropertyTrace trace);
        Task<bool> UpdateTraceAsync(string id, PropertyTrace trace);
        Task<bool> DeleteTraceAsync(string id);
    }
}