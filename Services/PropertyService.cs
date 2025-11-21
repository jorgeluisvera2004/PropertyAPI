using PropertyAPI.Models;
using PropertyAPI.DTOs;
using PropertyAPI.Repositories;

namespace PropertyAPI.Services
{
    public class PropertyService : IPropertyService
    {
        private readonly IPropertyRepository _propertyRepository;
        private readonly IOwnerRepository _ownerRepository;
        private readonly IPropertyImageRepository _propertyImageRepository;
        private readonly IPropertyTraceRepository _propertyTraceRepository;

        public PropertyService(
            IPropertyRepository propertyRepository, 
            IOwnerRepository ownerRepository,
            IPropertyImageRepository propertyImageRepository,
            IPropertyTraceRepository propertyTraceRepository)
        {
            _propertyRepository = propertyRepository;
            _ownerRepository = ownerRepository;
            _propertyImageRepository = propertyImageRepository;
            _propertyTraceRepository = propertyTraceRepository;
        }

        public async Task<PagedResponse<PropertyListResponse>> GetPropertiesAsync(PropertyFilterRequest filter)
        {
            var pagedProperties = await _propertyRepository.GetPropertiesAsync(filter);
            
            // Obtener IDs únicos para optimizar consultas
            var propertyIds = pagedProperties.Data.Select(p => p.Id).ToList();
            var ownerIds = pagedProperties.Data.Select(p => p.IdOwner).Distinct().ToList();

            // Obtener datos relacionados en paralelo
            var ownersTask = _ownerRepository.GetOwnersByIdsAsync(ownerIds);
            var imagesTask = _propertyImageRepository.GetImagesByPropertyIdsAsync(propertyIds);

            await Task.WhenAll(ownersTask, imagesTask);

            var owners = ownersTask.Result;
            var allImages = imagesTask.Result;

            var ownersDict = owners.ToDictionary(o => o.Id, o => o);
            var imagesByProperty = allImages.GroupBy(img => img.IdProperty)
                                           .ToDictionary(g => g.Key, g => g.ToList());
            var propertyList = pagedProperties.Data.Select(property =>
            {
                ownersDict.TryGetValue(property.IdOwner, out var owner);
                imagesByProperty.TryGetValue(property.Id, out var propertyImages);
                
                return MapToPropertyListResponse(property, owner, propertyImages);
            }).ToList();

            return new PagedResponse<PropertyListResponse>
            {
                Data = propertyList,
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

            // Obtener datos relacionados en paralelo
            var ownerTask = _ownerRepository.GetOwnerByIdAsync(property.IdOwner);
            var imagesTask = _propertyImageRepository.GetImagesByPropertyIdAsync(id);
            var tracesTask = _propertyTraceRepository.GetTracesByPropertyIdAsync(id);

            await Task.WhenAll(ownerTask, imagesTask, tracesTask);

            var owner = ownerTask.Result;
            var images = imagesTask.Result;
            var traces = tracesTask.Result;

            return MapToPropertyDetailResponse(property, owner, images, traces);
        }

        private static PropertyListResponse MapToPropertyListResponse(
            Property property, 
            Owner? owner, 
            List<PropertyImage>? images = null)
        {
            return new PropertyListResponse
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
                } : new OwnerResponse(),
                Images = images?.Select(img => new PropertyImageResponse
                {
                    Id = img.Id,
                    File = img.File,
                    Enabled = img.Enabled,
                    Order = img.Order
                }).ToList() ?? new List<PropertyImageResponse>()
            };
        }

        // Método existente para detalles (con traces)
        private static PropertyDetailResponse MapToPropertyDetailResponse(
            Property property, 
            Owner? owner, 
            List<PropertyImage>? images = null,
            List<PropertyTrace>? traces = null)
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
                } : new OwnerResponse(),
                Images = images?.Select(img => new PropertyImageResponse
                {
                    Id = img.Id,
                    File = img.File,
                    Enabled = img.Enabled,
                    Order = img.Order
                }).ToList() ?? new List<PropertyImageResponse>(),
                // ✅ Solo en detalles: incluir traces
                Traces = traces?.Select(trace => new PropertyTraceResponse
                {
                    Id = trace.Id,
                    DateSale = trace.DateSale,
                    Name = trace.Name,
                    Value = trace.Value,
                    Tax = trace.Tax
                }).ToList() ?? new List<PropertyTraceResponse>()
            };
        }
    }
}