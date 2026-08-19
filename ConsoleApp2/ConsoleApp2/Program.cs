using Microsoft.Data.SqlClient;

string connectionString =
    "Server=localhost;Database=HospitalDB;Trusted_Connection=True;TrustServerCertificate=True;";

using SqlConnection connection = new SqlConnection(connectionString);

connection.Open();

Console.Write("Enter Name: ");
string name = Console.ReadLine();

Console.Write("Enter Age: ");
int age = Convert.ToInt32(Console.ReadLine());

Console.Write("Enter Gender: ");
string gender = Console.ReadLine();

Console.Write("Enter Disease: ");
string disease = Console.ReadLine();

Console.Write("Enter PhoneNumber: ");
long phonenumber = Convert.ToInt64(Console.ReadLine());

string query =
    "INSERT INTO Patients(Name, Age, Gender, Disease, PhoneNumber) VALUES (@name, @age, @gender, @disease, @phonenumber)";

using SqlCommand command = new SqlCommand(query, connection);

command.Parameters.AddWithValue("@name", name);
command.Parameters.AddWithValue("@age", age);
command.Parameters.AddWithValue("@disease", disease);
command.Parameters.AddWithValue("@gender", gender);
command.Parameters.AddWithValue("@phonenumber", phonenumber);

command.ExecuteNonQuery();

Console.WriteLine("Patient added successfully!");
