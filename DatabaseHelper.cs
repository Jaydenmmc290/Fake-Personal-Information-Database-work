using System;
using System.Data;
using System.Data.SqlClient;
using NLog;

namespace Databasework
{
    // this is my helper class that handles all the database stuff so i dont have to write connection code everywhere
    public class DatabaseHelper
    {
        // set up logger so i can see whats happening when things go wrong
        private static readonly Logger Logger = LogManager.GetCurrentClassLogger();
        // store the connection string here so i only have to change it in one place
        private readonly string _connectionString;

        // constructor that runs when i create a new DatabaseHelper object
        public DatabaseHelper()
        {
            // connection string for my rotary database on the local sql express server
            _connectionString = @"Data Source=Rotaryprodw11\SQLexpress;Initial Catalog=RotaryDB;Integrated Security=True;";
            // log that everything started up ok
            Logger.Info("DatabaseHelper initialized");
        }

        // this method runs SELECT queries and gives me back the results in a DataTable
        public DataTable ExecuteQuery(string query)
        {
            // create a new datatable to hold the results
            DataTable dataTable = new DataTable();
            
            try
            {
                // open connection to the database (using means it closes automatically when done)
                using (SqlConnection connection = new SqlConnection(_connectionString))
                {
                    connection.Open();
                    Logger.Info("Database connection opened successfully");

                    // create the sql command with my query
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        // use adapter to fill the datatable with results
                        using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                        {
                            adapter.Fill(dataTable);
                            // log how many rows came back so i can check if it worked right
                            Logger.Info($"Query executed successfully. Rows returned: {dataTable.Rows.Count}");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // if something goes wrong log the error and the query that failed
                Logger.Error(ex, "Error executing query");
                Logger.Warn($"Query failed: {query}");
                // rethrow so the calling code knows it failed
                throw;
            }

            // return the datatable with all the results
            return dataTable;
        }

        // quick method to test if i can actually connect to the database
        public bool TestConnection()
        {
            try
            {
                // try to open a connection
                using (SqlConnection connection = new SqlConnection(_connectionString))
                {
                    connection.Open();
                    // if it worked log which server and database we connected to
                    Logger.Info($"Connection test successful - Server: {connection.DataSource}, Database: {connection.Database}");
                    return true;
                }
            }
            catch (SqlException sqlEx)
            {
                // sql specific errors like wrong server name or database doesnt exist
                Logger.Error(sqlEx, $"SQL Connection failed - Error: {sqlEx.Message}");
                Logger.Warn($"Connection string issue detected");
                return false;
            }
            catch (Exception ex)
            {
                // catch any other weird errors
                Logger.Error(ex, "Database connection test failed");
                return false;
            }
        }

        // this method is for INSERT UPDATE DELETE queries that dont return data
        public int ExecuteNonQuery(string query, SqlParameter[] parameters = null)
        {
            try
            {
                // open connection
                using (SqlConnection connection = new SqlConnection(_connectionString))
                {
                    connection.Open();
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        // if i passed in parameters add them to prevent sql injection
                        if (parameters != null)
                        {
                            command.Parameters.AddRange(parameters);
                        }

                        // run the query and get how many rows were changed
                        int rowsAffected = command.ExecuteNonQuery();
                        Logger.Info($"Query executed. Rows affected: {rowsAffected}");
                        // return number of rows affected so i know if it worked
                        return rowsAffected;
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.Error(ex, "Error executing non-query command");
                Logger.Warn($"Query failed: {query}");
                throw;
            }
        }
    }
}