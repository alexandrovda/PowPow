using Core.Storage;

namespace Core.Domain
{
    [CollectionName("locations")]
    public class Location : IMongoStored
    {
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public string Name { get; set; }
        public string Id { get; set; }

        public ForecastLink[] ForecastLinks { get; set; }
        public WebcamLink[] WebcamLinks { get; set; }
    }
}