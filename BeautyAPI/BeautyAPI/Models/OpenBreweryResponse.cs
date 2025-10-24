namespace BeautyAPI.Models
{
    public class OpenBreweryResponse
    {
        public string id { get; set; }
        public string name { get; set; }
        public string brewery_type { get; set; }
        public string city { get; set; }
        public string state { get; set; }
        public string country { get; set; }
        public string phone { get; set; }
        public double? latitude { get; set; }
        public double? longitude { get; set; }
    }
}
