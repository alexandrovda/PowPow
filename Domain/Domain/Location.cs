using Domain.Storage;

namespace Domain.Domain
{
    public class Location : MongoStored
    {
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public string Name { get; set; }
    }
}