using Core.Domain;
using MongoDB.Bson.Serialization.Attributes;

namespace Core.Storage
{
    public interface IMongoStored
    {
        [BsonId]
        public string Id { get; set; }
    }
}