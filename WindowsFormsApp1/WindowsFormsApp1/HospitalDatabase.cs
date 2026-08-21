using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace WindowsFormsApp1
{
    /// <summary>
    /// Single place holding the hospital connection string and the ADO.NET
    /// boilerplate (open connection, add parameters, execute, dispose).
    /// </summary>
    internal static class HospitalDatabase
    {
        public const string ConnectionString =
            "Server=localhost;Database=HospitalDB;Trusted_Connection=True;TrustServerCertificate=True";

        public static SqlConnection OpenConnection()
        {
            SqlConnection connection = new SqlConnection(ConnectionString);
            connection.Open();
            return connection;
        }

        public static SqlCommand CreateCommand(
            SqlConnection connection,
            string sql,
            IDictionary<string, object> parameters = null)
        {
            SqlCommand command = new SqlCommand(sql, connection);
            AddParameters(command.Parameters, parameters);
            return command;
        }

        public static int ExecuteNonQuery(
            string sql,
            IDictionary<string, object> parameters = null)
        {
            using (SqlConnection connection = OpenConnection())
            using (SqlCommand command = CreateCommand(connection, sql, parameters))
            {
                return command.ExecuteNonQuery();
            }
        }

        public static object ExecuteScalar(
            string sql,
            IDictionary<string, object> parameters = null)
        {
            using (SqlConnection connection = OpenConnection())
            using (SqlCommand command = CreateCommand(connection, sql, parameters))
            {
                object result = command.ExecuteScalar();
                return result == DBNull.Value ? null : result;
            }
        }

        public static string ExecuteScalarString(
            string sql,
            IDictionary<string, object> parameters = null)
        {
            object result = ExecuteScalar(sql, parameters);
            return result == null ? string.Empty : result.ToString();
        }

        public static DataTable ExecuteQuery(
            string sql,
            IDictionary<string, object> parameters = null)
        {
            using (SqlConnection connection = OpenConnection())
            using (SqlDataAdapter adapter = new SqlDataAdapter(sql, connection))
            {
                AddParameters(adapter.SelectCommand.Parameters, parameters);

                DataTable table = new DataTable();
                adapter.Fill(table);
                return table;
            }
        }

        /// <summary>
        /// Reads the first row of <paramref name="sql"/> and hands it to
        /// <paramref name="readRow"/>. Returns false when no row matched.
        /// </summary>
        public static bool ReadFirstRow(
            string sql,
            IDictionary<string, object> parameters,
            Action<IDataRecord> readRow)
        {
            using (SqlConnection connection = OpenConnection())
            using (SqlCommand command = CreateCommand(connection, sql, parameters))
            using (SqlDataReader reader = command.ExecuteReader())
            {
                if (!reader.Read())
                    return false;

                readRow(reader);
                return true;
            }
        }

        /// <summary>
        /// Reads every row of <paramref name="sql"/> and hands each one to
        /// <paramref name="readRow"/>.
        /// </summary>
        public static void ReadRows(
            string sql,
            IDictionary<string, object> parameters,
            Action<IDataRecord> readRow)
        {
            using (SqlConnection connection = OpenConnection())
            using (SqlCommand command = CreateCommand(connection, sql, parameters))
            using (SqlDataReader reader = command.ExecuteReader())
            {
                while (reader.Read())
                    readRow(reader);
            }
        }

        public static IDictionary<string, object> Parameters(
            string name,
            object value)
        {
            return new Dictionary<string, object> { { name, value } };
        }

        private static void AddParameters(
            SqlParameterCollection target,
            IDictionary<string, object> parameters)
        {
            if (parameters == null)
                return;

            foreach (KeyValuePair<string, object> parameter in parameters)
                target.AddWithValue(parameter.Key, parameter.Value ?? DBNull.Value);
        }
    }
}
