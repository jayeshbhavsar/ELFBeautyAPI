namespace BeautyAPI.DTOs
{
    public record BreweryListItemDto
    {
        public string Name { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string? Phone { get; set; }
    }
}
