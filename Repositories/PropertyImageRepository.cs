using MongoDB.Driver;
using PropertyAPI.Models;
using PropertyAPI.Configuration;

namespace PropertyAPI.Repositories
{
    public class PropertyImageRepository : IPropertyImageRepository
    {
        private readonly IMongoCollection<PropertyImage> _propertyImages;

        public PropertyImageRepository(IMongoDatabase database, MongoDBSettings settings)
        {
            _propertyImages = database.GetCollection<PropertyImage>("propertyImages");
            CreateIndexesSafe();
        }

        private void CreateIndexesSafe()
        {
            try
            {
                // Índice para búsqueda por propiedad
                var propertyIndex = new CreateIndexModel<PropertyImage>(
                    Builders<PropertyImage>.IndexKeys.Ascending(x => x.IdProperty),
                    new CreateIndexOptions { Name = "PropertyIndex" });

                // Índice compuesto para propiedad + habilitado
                var propertyEnabledIndex = new CreateIndexModel<PropertyImage>(
                    Builders<PropertyImage>.IndexKeys.Combine(
                        Builders<PropertyImage>.IndexKeys.Ascending(x => x.IdProperty),
                        Builders<PropertyImage>.IndexKeys.Ascending(x => x.Enabled)
                    ),
                    new CreateIndexOptions { Name = "PropertyEnabledIndex" });

                _propertyImages.Indexes.CreateOne(propertyIndex);
                _propertyImages.Indexes.CreateOne(propertyEnabledIndex);
            }
            catch (MongoCommandException ex) when (ex.Code == 85)
            {
                Console.WriteLine($"Índice ya existe: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error creando índices: {ex.Message}");
            }
        }

        public async Task<List<PropertyImage>> GetImagesByPropertyIdAsync(string propertyId)
        {
            return await _propertyImages
                .Find(img => img.IdProperty == propertyId && img.Enabled)
                .SortBy(img => img.Order)
                .ThenBy(img => img.CreatedAt)
                .ToListAsync();
        }

        public async Task<List<PropertyImage>> GetImagesByPropertyIdsAsync(List<string> propertyIds)
        {
            var filter = Builders<PropertyImage>.Filter.In(x => x.IdProperty, propertyIds) &
                        Builders<PropertyImage>.Filter.Eq(x => x.Enabled, true);
            
            return await _propertyImages
                .Find(filter)
                .SortBy(img => img.Order)
                .ThenBy(img => img.CreatedAt)
                .ToListAsync();
        }

        public async Task<PropertyImage> CreateImageAsync(PropertyImage image)
        {
            await _propertyImages.InsertOneAsync(image);
            return image;
        }

        public async Task<bool> UpdateImageAsync(string id, PropertyImage image)
        {
            var result = await _propertyImages.ReplaceOneAsync(img => img.Id == id, image);
            return result.IsAcknowledged && result.ModifiedCount > 0;
        }

        public async Task<bool> DeleteImageAsync(string id)
        {
            var result = await _propertyImages.DeleteOneAsync(img => img.Id == id);
            return result.IsAcknowledged && result.DeletedCount > 0;
        }

        public async Task<bool> DisableImageAsync(string id)
        {
            var update = Builders<PropertyImage>.Update.Set(img => img.Enabled, false);
            var result = await _propertyImages.UpdateOneAsync(img => img.Id == id, update);
            return result.IsAcknowledged && result.ModifiedCount > 0;
        }
    }
}