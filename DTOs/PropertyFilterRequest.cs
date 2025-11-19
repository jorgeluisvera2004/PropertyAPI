namespace PropertyAPI.DTOs
{
    public class PropertyFilterRequest : PaginationRequest
    {
        public string? Name { get; set; }
        public string? Address { get; set; }
        public decimal? MinPrice { get; set; }
        public decimal? MaxPrice { get; set; }
    }
}