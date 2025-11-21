namespace PropertyAPI.DTOs
{
    public class PropertyListResponse
    {
        public string Id { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public string CodeInternal { get; set; } = string.Empty;
        public int Year { get; set; }
        public OwnerResponse Owner { get; set; } = new();
        public List<PropertyImageResponse> Images { get; set; } = new();
    }

}