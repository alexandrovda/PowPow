using Domain.Domain;
using MongoDB.Bson.Serialization.Attributes;

namespace Domain.Storage
{
    public interface IMongoStored
    {
        [BsonId]
        public string Id { get; set; }
    }
}