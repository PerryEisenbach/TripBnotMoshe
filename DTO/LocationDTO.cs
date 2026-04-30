namespace DTO
{
    public class LocationDTO
    {
        public string UserId { get; set; } = string.Empty;

        public double Latitude { get; set; }

        public double Longitude { get; set; }

        public DateTimeOffset Time { get; set; }
    }
}