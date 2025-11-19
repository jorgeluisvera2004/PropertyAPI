using PropertyAPI.Models;
using PropertyAPI.DTOs;
using PropertyAPI.Repositories;

namespace PropertyAPI.Services
{
    public class PropertyService : IPropertyService
    {
        private readonly IPropertyRepository _propertyRepository;
        private readonly IOwnerRepository _ownerRepository;

        public PropertyService(IPropertyRepository propertyRepository, IOwnerRepository ownerRepository)
        {
            _propertyRepository = propertyRepository;
            _ownerRepository = ownerRepository;
        }

        public async Task<PagedResponse<PropertyDetailResponse>> GetPropertiesAsync(PropertyFilterRequest filter)
        {
            var pagedProperties = await _propertyRepository.GetPropertiesAsync(filter);
            
            // Obtener IDs de owners únicos
            var ownerIds = pagedProperties.Data.Select(p => p.IdOwner).Distinct().ToList();
            var owners = await _ownerRepository.GetOwnersByIdsAsync(ownerIds);
            var ownersDict = owners.ToDictionary(o => o.Id, o => o);

            // Mapear a DTO de respuesta
            var propertyDetails = pagedProperties.Data.Select(property =>
            {
                ownersDict.TryGetValue(property.IdOwner, out var owner);
                return MapToPropertyDetailResponse(property, owner);
            }).ToList();

            return new PagedResponse<PropertyDetailResponse>
            {
                Data = propertyDetails,
                PageNumber = pagedProperties.PageNumber,
                PageSize = pagedProperties.PageSize,
                TotalPages = pagedProperties.TotalPages,
                TotalRecords = pagedProperties.TotalRecords
            };
        }

        public async Task<PropertyDetailResponse?> GetPropertyDetailAsync(string id)
        {
            var property = await _propertyRepository.GetPropertyByIdAsync(id);
            if (property == null) return null;

            var owner = await _ownerRepository.GetOwnerByIdAsync(property.IdOwner);
            return MapToPropertyDetailResponse(property, owner);
        }

        private static PropertyDetailResponse MapToPropertyDetailResponse(Property property, Owner? owner)
        {
            return new PropertyDetailResponse
            {
                Id = property.Id,
                Name = property.Name,
                Address = property.Address,
                Price = property.Price,
                CodeInternal = property.CodeInternal,
                Year = property.Year,
                Owner = owner != null ? new OwnerResponse
                {
                    Id = owner.Id,
                    Name = owner.Name,
                    Address = owner.Address,
                    Photo = owner.Photo,
                    Birthday = owner.Birthday
                } : new OwnerResponse()
            };
        }
    }
}