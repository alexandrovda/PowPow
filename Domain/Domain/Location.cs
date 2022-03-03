using Domain.Storage;

namespace Domain.Domain
{
    [CollectionName("locations")]
    public class Location : IMongoStored
    {
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public string Name { get; set; }
        public string Id { get; set; }
    }
}