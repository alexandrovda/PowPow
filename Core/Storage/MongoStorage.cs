using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Threading.Tasks;
using Domain.Storage;
using MongoDB.Bson;
using MongoDB.Driver;

namespace Core.Storage
{
    public class MongoStorage<T>
    where T : IMongoStored
    {
        private readonly IMongoClient _mongoClient;
        private readonly string _dataBaseName;
        private readonly IMongoDatabase _database;
        private readonly string _collectionName = ((CollectionNameAttribute) Attribute.GetCustomAttribute(typeof(T), typeof (CollectionNameAttribute)))
            .CollectionName;

        public MongoStorage(string connectionString, string dataBaseName)
        {
            _mongoClient = new MongoClient(connectionString);
            _dataBaseName = dataBaseName;
            _database = _mongoClient.GetDatabase(_dataBaseName);;
        }

        public Task<List<T>> GetAllItems()
        {
            return _database.GetCollection<T>(_collectionName).Find(_ => true).ToListAsync();
        }
        
        public Task<List<T>> GetItems(Expression<Func<T, bool>> filter)
        {
            return _database.GetCollection<T>(_collectionName).Find(filter).ToListAsync();
        }
        
        public Task<T> GetItem(string id)
        {
            return _database.GetCollection<T>(_collectionName).Find(item => item.Id == id).SingleAsync();
        }

        public Task AddItem(T item)
        {
            item.Id = ObjectId.GenerateNewId().ToString();
            return _database.GetCollection<T>(_collectionName).InsertOneAsync(item);
        }

        public Task UpdateItem(T item)
        {
            if (item.Id == null)
            {
                throw new InvalidOperationException("Updating item with null Id");
            }

            return _database.GetCollection<T>(_collectionName).ReplaceOneAsync(dbItem => dbItem.Id == item.Id, item);
        }
        
        public Task DeleteItem(T item)
        {
            return _database.GetCollection<T>(_collectionName)
                .DeleteOneAsync(dbItem => dbItem.Id == item.Id);
        }
    }
}