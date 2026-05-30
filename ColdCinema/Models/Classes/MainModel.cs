using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Web;
using System.Data.SQLite;
using ColdCinema.DAL;
using System.Security.Cryptography;

namespace ColdCinema.Models.Classes
{
    /// <summary>
    /// The base class for all models, providing common functionality for database operations.
    /// </summary>
    public static class MainModel
    {
        /// <summary>
        /// The connection string used for database connections.
        /// </summary>
        internal static readonly string _connectionString = "Data Source=" + HttpContext.Current.Server.MapPath("~/App_Data/MainDB.db");



        /// <summary>
        /// Executes a query that returns a single row (e.g., SELECT with WHERE clause).
        /// </summary>
        /// <param name="query">The SQL query to execute.</param>
        /// <param name="parameters">A dictionary of parameter names and their values.</param>
        /// <returns>A DataRow representing the result, or null if no rows were found.</returns>
        public static DataRow ExecuteSingleRowQuery(string query, Dictionary<string, object> parameters = null)
        {
            using (var connection = new SQLiteConnection(_connectionString))
            {
                connection.Open();

                SqlitePragma.InitializeDatabase(connection);

                using (var command = new SQLiteCommand(query, connection))
                {
                    AddParametersToCommand(command, parameters);
                    using (var adapter = new SQLiteDataAdapter(command)) //new SqlDataAdapter(command)
                    {
                        var table = new DataTable();
                        adapter.Fill(table);
                        return table.Rows.Count > 0 ? table.Rows[0] : null;
                    }
                }
            }
        }



        /// <summary>
        /// Executes a query that returns multiple rows (e.g., SELECT without specific filtering).
        /// </summary>
        /// <param name="query">The SQL query to execute.</param>
        /// <param name="parameters">A dictionary of parameter names and their values.</param>
        /// <returns>A DataTable containing the query results.</returns>
        public static DataTable ExecuteMultiRowQuery(string query, Dictionary<string, object> parameters = null)
        {
            using (var connection = new SQLiteConnection(_connectionString))
            {
                connection.Open();

                SqlitePragma.InitializeDatabase(connection);

                using (var command = new SQLiteCommand(query, connection))
                {
                    AddParametersToCommand(command, parameters);

                    using (var reader = command.ExecuteReader())
                    {
                        var table = new DataTable();
                        table.Load(reader);
                        return table;
                    }
                }
            }
        }



        /// <summary>
        /// Executes a non-query SQL statement (e.g., INSERT, UPDATE, DELETE).
        /// </summary>
        /// <param name="query">The SQL query to execute.</param>
        /// <param name="parameters">A dictionary of parameter names and their values.</param>
        /// <returns>The number of rows affected.</returns>
        public static int ExecuteNonQuery(string query, Dictionary<string, object> parameters = null)
        {
            using (var connection = new SQLiteConnection(_connectionString))
            {
                connection.Open();

                SqlitePragma.InitializeDatabase(connection);

                using (var command = new SQLiteCommand(query, connection))
                {
                    AddParametersToCommand(command, parameters);
                    return command.ExecuteNonQuery();
                }
            }
        }



        /// <summary>
        /// Executes a scalar SQL query and returns a single value (e.g., COUNT, MAX).
        /// </summary>
        /// <param name="query">The SQL query to execute.</param>
        /// <param name="parameters">A dictionary of parameter names and their values.</param>
        /// <returns>The scalar value resulting from the query.</returns>
        public static object ExecuteScalar(string query, Dictionary<string, object> parameters = null)
        {
            using (var connection = new SQLiteConnection(_connectionString))
            {
                connection.Open();

                SqlitePragma.InitializeDatabase(connection);

                using (var command = new SQLiteCommand(query, connection))
                {
                    AddParametersToCommand(command, parameters);
                    return command.ExecuteScalar();
                }
            }
        }



        /// <summary>
        /// Adds parameters to a SQL command.
        /// </summary>
        /// <param name="command">The SQL command to add parameters to.</param>
        /// <param name="parameters">A dictionary of parameter names and their values.</param>
        private static void AddParametersToCommand(SQLiteCommand command, Dictionary<string, object> parameters)
        {
            if (parameters != null)
            {
                foreach (var param in parameters)
                {
                    command.Parameters.Add(new SQLiteParameter(param.Key, param.Value ?? DBNull.Value));
                }
            }
        }

        /// <summary>
        /// Handles database-related exceptions.
        /// </summary>
        /// <param name="ex">The exception to handle.</param>
        public static void HandleError(Exception ex)
        {
            // Log the error or rethrow as a custom exception
            Console.WriteLine(ex.Message);
        }



        public static Random CreateSecureRandom()
        {
            byte[] seedBytes = new byte[4];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(seedBytes);
            }
            int seed = BitConverter.ToInt32(seedBytes, 0);
            return new Random(seed);
        }


        /// <summary>
        /// Generates a random Int-64 number starting from 429496729800000 at least and 9223372036854775807 at most.
        /// </summary>
        /// <remarks>Checks if the ID is existent or not and if so regenerates new one.</remarks>
        /// <param name="tableName">The name of the table to execute the SQL command.</param>
        /// <param name="fieldName">The name of the field to execute the SQL command.</param>
        /// <returns>The generated random long number.</returns>
        public static long GetRandomID(string tableName, string fieldName)
        {
            long id;
            Random random = CreateSecureRandom();
            do id = random.Next(random.Next(100000, 1000000), int.MaxValue) * 4294967298;
            while (CheckRandomIDIsExist(tableName, fieldName, id));
            return id;
        }



        /// <summary>
        /// Checks if the ID present in the table from the field name.
        /// </summary>
        /// <param name="tableName">The name of the table to check from.</param>
        /// <param name="fieldName">The name of the field in the table to check to.</param>
        /// <param name="id">The ID value to compare.</param>
        /// <returns>True if the ID exists. False otherwise.</returns>
        private static bool CheckRandomIDIsExist(string tableName, string fieldName, long id)
        {
            try
            {
                string query = $"SELECT * FROM {tableName} WHERE {fieldName} = @ID";
                var parameters = new Dictionary<string, object> { { "@ID", id } };
                return ExecuteMultiRowQuery(query, parameters).Rows.Count > 0;

            }
            catch (Exception ex)
            {
                throw new Exception("'tableName' or 'fieldName' are incorrect!\n\n" + ex.ToString());
            }
        }
    }
}