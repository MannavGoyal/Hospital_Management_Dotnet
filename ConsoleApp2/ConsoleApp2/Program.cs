using Microsoft.Data.SqlClient;

string connectionString =
    "Server=localhost;Database=HospitalDB;Trusted_Connection=True;TrustServerCertificate=True;";

Console.Write("Enter Name: ");
string name = Console.ReadLine() ?? string.Empty;

Console.Write("Enter Age: ");
int age = ReadInteger("Age");

Console.Write("Enter Gender: ");
string gender = Console.ReadLine() ?? string.Empty;

Console.Write("Enter Disease: ");
string disease = Console.ReadLine() ?? string.Empty;

Console.Write("Enter PhoneNumber: ");
long phonenumber = ReadLong("PhoneNumber");

string query =
    "INSERT INTO Patients(Name, Age, Gender, Disease, PhoneNumber) VALUES (@name, @age, @gender, @disease, @phonenumber)";

try
{
    using SqlConnection connection = new SqlConnection(connectionString);
    connection.Open();

    using SqlCommand command = new SqlCommand(query, connection);

    command.Parameters.AddWithValue("@name", name);
    command.Parameters.AddWithValue("@age", age);
    command.Parameters.AddWithValue("@disease", disease);
    command.Parameters.AddWithValue("@gender", gender);
    command.Parameters.AddWithValue("@phonenumber", phonenumber);

    int rowsAffected = command.ExecuteNonQuery();
    if (rowsAffected == 0)
    {
        Console.Error.WriteLine("The patient was not added.");
        Environment.ExitCode = 1;
        return;
    }

    Console.WriteLine("Patient added successfully!");
}
catch (SqlException exception)
{
    Console.Error.WriteLine(
        "The patient could not be added because the database operation failed: {0}",
        exception.Message);
    Environment.ExitCode = 1;
}
catch (Exception exception)
{
    Console.Error.WriteLine(
        "The patient could not be added: {0}",
        exception.Message);
    Environment.ExitCode = 1;
}

static int ReadInteger(string fieldName)
{
    while (true)
    {
        string input = Console.ReadLine() ?? string.Empty;
        if (int.TryParse(input, out int value))
            return value;

        Console.Write("Please enter a valid number for {0}: ", fieldName);
    }
}

static long ReadLong(string fieldName)
{
    while (true)
    {
        string input = Console.ReadLine() ?? string.Empty;
        if (long.TryParse(input, out long value))
            return value;

        Console.Write("Please enter a valid number for {0}: ", fieldName);
    }
}
