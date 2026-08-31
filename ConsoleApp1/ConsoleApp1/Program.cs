using MongoDB.Bson;
using MongoDB.Driver;

var connectionString = Environment.GetEnvironmentVariable("MONGODB_URI");
if (string.IsNullOrWhiteSpace(connectionString))
{
    Console.Error.WriteLine(
        "MONGODB_URI is not set. Set it to a valid MongoDB connection string.");
    Environment.ExitCode = 1;
    return;
}

try
{
    var client = new MongoClient(connectionString);
    var database = client.GetDatabase("HospitalDB");
    var collection = database.GetCollection<BsonDocument>("Patients");
    var patients = collection.Find(new BsonDocument()).ToList();

    foreach (var patient in patients)
    {
        Console.WriteLine(patient);
    }

    Console.WriteLine("Read {0} patient(s).", patients.Count);
}
catch (MongoException exception)
{
    Console.Error.WriteLine(
        "Could not read patients from MongoDB: {0}",
        exception.Message);
    Environment.ExitCode = 1;
}
catch (Exception exception)
{
    Console.Error.WriteLine(
        "Could not read patients: {0}",
        exception.Message);
    Environment.ExitCode = 1;
}