using MongoDB.Bson;
using MongoDB.Driver;

var connectionString =
    Environment.GetEnvironmentVariable("HOSPITALDB_MONGO_CONNECTION_STRING");

if (string.IsNullOrWhiteSpace(connectionString))
{
    Console.Error.WriteLine(
        "Set the HOSPITALDB_MONGO_CONNECTION_STRING environment variable to the MongoDB connection string.");
    return 1;
}

var client = new MongoClient(connectionString);

var database = client.GetDatabase("HospitalDB");

var collection = database.GetCollection<BsonDocument>("Patients");

var patients = collection.Find(new BsonDocument()).ToList();

foreach (var patient in patients)
{
    Console.WriteLine(patient);
}

return 0;
