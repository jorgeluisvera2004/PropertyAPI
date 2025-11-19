using MongoDB.Driver;
using PropertyAPI.Models;
using PropertyAPI.DTOs;
using PropertyAPI.Configuration;

namespace PropertyAPI.Repositories
{
    public class PropertyRepository : IPropertyRepository
    {
        private readonly IMongoCollection<Property> _properties;

        public PropertyRepository(IMongoDatabase database, MongoDBSettings settings)
        {
            _properties = database.GetCollection<Property>(settings.PropertiesCollection);
            
            // Crear índices de manera segura
            CreateIndexesSafe();
        }

        private void CreateIndexesSafe()
        {
            try
            {
                // Verificar si ya existe algún índice antes de crear nuevos
                var existingIndexes = _properties.Indexes.List().ToList();
                
                // Crear índice de texto solo si no existe
                var textIndexKeys = Builders<Property>.IndexKeys.Text(p => p.Name).Text(p => p.Address);
                var textIndexModel = new CreateIndexModel<Property>(textIndexKeys, new CreateIndexOptions { Name = "TextSearch" });
                
                // Crear índice para precio
                var priceIndexModel = new CreateIndexModel<Property>(
                    Builders<Property>.IndexKeys.Ascending(p => p.Price),
                    new CreateIndexOptions { Name = "PriceIndex" });
                
                // Crear índice para owner
                var ownerIndexModel = new CreateIndexModel<Property>(
                    Builders<Property>.IndexKeys.Ascending(p => p.IdOwner),
                    new CreateIndexOptions { Name = "OwnerIndex" });

                // Crear índices solo si no existen
                _properties.Indexes.CreateOne(textIndexModel);
                _properties.Indexes.CreateOne(priceIndexModel);
                _properties.Indexes.CreateOne(ownerIndexModel);
            }
            catch (MongoCommandException ex) when (ex.Code == 85) // Código 85 = índice ya existe con diferente configuración
            {
                // Ignorar el error si el índice ya existe pero con configuración diferente
                Console.WriteLine($"Índice ya existe: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error creando índices: {ex.Message}");
            }
        }

        public async Task<PagedResponse<Property>> GetPropertiesAsync(PropertyFilterRequest filter)
        {
            var filterBuilder = Builders<Property>.Filter;
            var filters = new List<FilterDefinition<Property>>();

            // Aplicar filtros
            if (!string.IsNullOrEmpty(filter.Name))
                filters.Add(filterBuilder.Regex("name", new MongoDB.Bson.BsonRegularExpression(filter.Name, "i")));

            if (!string.IsNullOrEmpty(filter.Address))
                filters.Add(filterBuilder.Regex("address", new MongoDB.Bson.BsonRegularExpression(filter.Address, "i")));

            if (filter.MinPrice.HasValue)
                filters.Add(filterBuilder.Gte("price", filter.MinPrice.Value));

            if (filter.MaxPrice.HasValue)
                filters.Add(filterBuilder.Lte("price", filter.MaxPrice.Value));

            var combinedFilter = filters.Count > 0 ? filterBuilder.And(filters) : filterBuilder.Empty;

            // Ordenamiento
            var sortBuilder = Builders<Property>.Sort;
            var sortDefinition = filter.SortBy?.ToLower() switch
            {
                "id" => filter.SortDescending ? sortBuilder.Descending("_id") : sortBuilder.Ascending("_id"),
                _ => filter.SortDescending ? sortBuilder.Descending("price") : sortBuilder.Ascending("price")
            };

            // Paginación
            var totalRecords = await _properties.CountDocumentsAsync(combinedFilter);
            var totalPages = (int)Math.Ceiling((double)totalRecords / filter.PageSize);

            var properties = await _properties
                .Find(combinedFilter)
                .Sort(sortDefinition)
                .Skip((filter.PageNumber - 1) * filter.PageSize)
                .Limit(filter.PageSize)
                .ToListAsync();

            return new PagedResponse<Property>
            {
                Data = properties,
                PageNumber = filter.PageNumber,
                PageSize = filter.PageSize,
                TotalPages = totalPages,
                TotalRecords = totalRecords
            };
        }

        public async Task<Property?> GetPropertyByIdAsync(string id)
        {
            return await _properties.Find(p => p.Id == id).FirstOrDefaultAsync();
        }

        public async Task<Property> CreatePropertyAsync(Property property)
        {
            await _properties.InsertOneAsync(property);
            return property;
        }

        public async Task<Property?> UpdatePropertyAsync(string id, Property property)
        {
            var result = await _properties.ReplaceOneAsync(p => p.Id == id, property);
            return result.IsAcknowledged && result.ModifiedCount > 0 ? property : null;
        }

        public async Task<bool> DeletePropertyAsync(string id)
        {
            var result = await _properties.DeleteOneAsync(p => p.Id == id);
            return result.IsAcknowledged && result.DeletedCount > 0;
        }
    }
}