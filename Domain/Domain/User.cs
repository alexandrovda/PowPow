using System;
using Domain.Storage;

namespace Domain.Domain
{
    [CollectionName("user")]
    public class User : IMongoStored
    {
        private long TelegramId { get; set; }
        private string UserName { get; set; }
        private string FirstName { get; set; }
        private string LastName { get; set; }
        
        public string Id { get; set; }
    }

    public class CollectionNameAttribute : Attribute
    {
        public CollectionNameAttribute(string collectionName)
        {
            CollectionName = collectionName;
        }

        public string CollectionName { get;}
    }
}