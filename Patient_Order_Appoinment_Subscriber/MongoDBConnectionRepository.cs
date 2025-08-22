using MongoDB.Driver;

namespace Patient_Order_Appoinment_Subscriber
{
    public class MongoDBConnectionRepository
    {
        private readonly IMongoCollection<PatientEntity> _collection;

        public MongoDBConnectionRepository(string connectionString, string databaseName, string collectionName)
        {
            var client = new MongoClient(connectionString);
            var database = client.GetDatabase(databaseName);
            _collection = database.GetCollection<PatientEntity>(collectionName);
        }

        public async Task SaveAsync(PatientEntity message)
        {
            await _collection.InsertOneAsync(message);
        }
    }
}
