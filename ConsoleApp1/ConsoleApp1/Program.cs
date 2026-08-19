using MongoDB.Bson;
using MongoDB.Driver;

var client = new MongoClient(
    "mongodb+srv://mannavgoyal2005_db_user:ri3fT5a2fFiOZQRg@cluster0.a0lpov4.mongodb.net/?appName=Cluster0"
);

var database = client.GetDatabase("HospitalDB");

var collection = database.GetCollection<BsonDocument>("Patients");

var patients = collection.Find(new BsonDocument()).ToList();

foreach (var patient in patients)
{
    Console.WriteLine(patient);
}

Console.WriteLine("Patient inserted successfully!");