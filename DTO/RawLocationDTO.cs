namespace DTO
{
    public class RawLocationDTO
    {
        public string ID { get; set; } = string.Empty;

        public Coordinates Coordinates { get; set; } = new Coordinates();

        public DateTimeOffset Time { get; set; }
    }

    public class Coordinates
    {
        public DMS Longitude { get; set; } = new DMS();
        public DMS Latitude { get; set; } = new DMS();
    }

    public class DMS
    {
        public int Degrees { get; set; }
        public int Minutes { get; set; }
        public int Seconds { get; set; }
    }
}