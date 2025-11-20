namespace PropertyAPI.DTOs
{
    public class PropertyDetailResponse
    {
        public string Id { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public string CodeInternal { get; set; } = string.Empty;
        public int Year { get; set; }
        public OwnerResponse Owner { get; set; } = new();
        public List<PropertyImageResponse> Images { get; set; } = new();
        public List<PropertyTraceResponse> Traces { get; set; } = new(); // 🆕 Nueva propiedad
    }

    public class OwnerResponse
    {
        public string Id { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string Photo { get; set; } = string.Empty;
        public DateTime Birthday { get; set; }
    }

    public class PropertyImageResponse
    {
        public string Id { get; set; } = string.Empty;
        public string File { get; set; } = string.Empty;
        public bool Enabled { get; set; }
        public int Order { get; set; }
    }

    // 🆕 Nuevo DTO para PropertyTrace
    public class PropertyTraceResponse
    {
        public string Id { get; set; } = string.Empty;
        public DateTime DateSale { get; set; }
        public string Name { get; set; } = string.Empty;
        public decimal Value { get; set; }
        public decimal Tax { get; set; }
        public decimal TotalValue => Value + Tax;
    }
}