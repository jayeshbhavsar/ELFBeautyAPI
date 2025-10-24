namespace BeautyAPI.DTOs
{
    public record BreweryDto
    {
        public string Id { get; init; }
        public string Name { get; init; }
        public string BreweryType { get; init; }
        public string City { get; init; }
        public string State { get; init; }
        public string Country { get; init; }
        public string Phone { get; init; }
        public double? Latitude { get; init; }
        public double? Longitude { get; init; }
    }
}
