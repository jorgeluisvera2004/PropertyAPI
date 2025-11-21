namespace PropertyAPI.Configuration
{
    public class MongoDBSettings
    {
        public string ConnectionString { get; set; } = string.Empty;
        public string DatabaseName { get; set; } = string.Empty;
        public string PropertiesCollection { get; set; } = "properties";
        public string OwnersCollection { get; set; } = "owners";
        public string PropertyImagesCollection { get; set; } = "propertyImages";
        public string PropertyTracesCollection { get; set; } = "propertyTraces";
    }
}