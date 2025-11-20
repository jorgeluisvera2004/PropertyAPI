using MongoDB.Driver;
using PropertyAPI.Models;
using PropertyAPI.Configuration;

namespace PropertyAPI.Repositories
{
    public class PropertyTraceRepository : IPropertyTraceRepository
    {
        private readonly IMongoCollection<PropertyTrace> _propertyTraces;

        public PropertyTraceRepository(IMongoDatabase database, MongoDBSettings settings)
        {
            _propertyTraces = database.GetCollection<PropertyTrace>("propertyTraces");
            CreateIndexesSafe();
        }

        private void CreateIndexesSafe()
        {
            try
            {
                // Índice para búsqueda por propiedad
                var propertyIndex = new CreateIndexModel<PropertyTrace>(
                    Builders<PropertyTrace>.IndexKeys.Ascending(x => x.IdProperty),
                    new CreateIndexOptions { Name = "PropertyIndex" });

                // Índice para fechas de venta
                var dateSaleIndex = new CreateIndexModel<PropertyTrace>(
                    Builders<PropertyTrace>.IndexKeys.Descending(x => x.DateSale),
                    new CreateIndexOptions { Name = "DateSaleIndex" });

                _propertyTraces.Indexes.CreateOne(propertyIndex);
                _propertyTraces.Indexes.CreateOne(dateSaleIndex);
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

        public async Task<List<PropertyTrace>> GetTracesByPropertyIdAsync(string propertyId)
        {
            return await _propertyTraces
                .Find(trace => trace.IdProperty == propertyId)
                .SortByDescending(trace => trace.DateSale)
                .ToListAsync();
        }

        public async Task<List<PropertyTrace>> GetTracesByPropertyIdsAsync(List<string> propertyIds)
        {
            var filter = Builders<PropertyTrace>.Filter.In(x => x.IdProperty, propertyIds);
            
            return await _propertyTraces
                .Find(filter)
                .SortByDescending(trace => trace.DateSale)
                .ToListAsync();
        }

        public async Task<PropertyTrace> CreateTraceAsync(PropertyTrace trace)
        {
            await _propertyTraces.InsertOneAsync(trace);
            return trace;
        }

        public async Task<bool> UpdateTraceAsync(string id, PropertyTrace trace)
        {
            var result = await _propertyTraces.ReplaceOneAsync(t => t.Id == id, trace);
            return result.IsAcknowledged && result.ModifiedCount > 0;
        }

        public async Task<bool> DeleteTraceAsync(string id)
        {
            var result = await _propertyTraces.DeleteOneAsync(t => t.Id == id);
            return result.IsAcknowledged && result.DeletedCount > 0;
        }
    }
}