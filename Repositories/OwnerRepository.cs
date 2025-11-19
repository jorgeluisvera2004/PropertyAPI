using MongoDB.Driver;
using PropertyAPI.Models;
using PropertyAPI.Configuration;

namespace PropertyAPI.Repositories
{
    public class OwnerRepository : IOwnerRepository
    {
        private readonly IMongoCollection<Owner> _owners;

        public OwnerRepository(IMongoDatabase database, MongoDBSettings settings)
        {
            _owners = database.GetCollection<Owner>(settings.OwnersCollection);
            
            // Crear índice de manera segura
            CreateIndexSafe();
        }

        private void CreateIndexSafe()
        {
            try
            {
                // Crear índice para nombre
                var nameIndexModel = new CreateIndexModel<Owner>(
                    Builders<Owner>.IndexKeys.Ascending(o => o.Name),
                    new CreateIndexOptions { Name = "NameIndex" });

                _owners.Indexes.CreateOne(nameIndexModel);
            }
            catch (MongoCommandException ex) when (ex.Code == 85)
            {
                // Ignorar el error si el índice ya existe
                Console.WriteLine($"Índice ya existe: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error creando índice: {ex.Message}");
            }
        }

        public async Task<Owner?> GetOwnerByIdAsync(string id)
        {
            return await _owners.Find(o => o.Id == id).FirstOrDefaultAsync();
        }

        public async Task<List<Owner>> GetOwnersByIdsAsync(List<string> ids)
        {
            var filter = Builders<Owner>.Filter.In("_id", ids);
            return await _owners.Find(filter).ToListAsync();
        }
    }
}