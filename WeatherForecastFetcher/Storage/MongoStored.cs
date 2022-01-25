using MongoDB.Bson.Serialization.Attributes;

namespace WeatherForecastFetcher.Storage
{
    public class MongoStored
    {
        [BsonId]
        public string Id { get; set; }
    }
}