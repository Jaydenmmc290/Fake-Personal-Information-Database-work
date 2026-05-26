using System;
using System.Data;
using System.Data.SqlClient;
using System.Threading;
using System.Threading.Tasks;
using NLog;

namespace Databasework
{
    // this is my singleton class so i only ever have one database manager instance running
    // sealed means nobody can inherit from it
    public sealed class DatabaseManager
    {
        // logger so i can track what queries are running
        private static readonly Logger logger = LogManager.GetCurrentClassLogger();
        // lazy loading means the instance only gets created when someone actually uses it
        private static readonly Lazy<DatabaseManager> _instance = new Lazy<DatabaseManager>(() => new DatabaseManager());
        // store my connection string here
        private readonly string _connectionString;

        // private constructor so nobody can create new instances from outside
        // only way to get this is through the Instance property
        private DatabaseManager()
        {
            // connection to my rotary database on sql express
            _connectionString = @"Data Source=Rotaryprodw11\SQLexpress;Initial Catalog=RotaryDB;Integrated Security=True";
            logger.Info("DatabaseManager initialized");
        }

        // this is how everyone gets the single instance
        public static DatabaseManager Instance => _instance.Value;

        // expose the connection string in case i need it elsewhere
        public string ConnectionString => _connectionString;

        // NEW METHOD: Get a new SqlConnection for use with Dapper or manual queries
        // Caller is responsible for disposing the connection
        public SqlConnection GetConnection()
        {
            logger.Debug("Creating new SqlConnection");
            return new SqlConnection(_connectionString);
        }

        // async method for INSERT UPDATE DELETE queries that dont return data
        // supports cancellation and progress reporting
        public async Task<int> ExecuteNonQueryAsync(string query, SqlParameter[] parameters = null, IProgress<string> progress = null, CancellationToken cancellationToken = default)
        {
            try
            {
                // log the query im about to run for debugging
                logger.Debug($"Executing: {query}");

                // open connection and create command (using means auto cleanup)
                using (SqlConnection conn = new SqlConnection(_connectionString))
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    // wait for connection to open without blocking the ui thread
                    await conn.OpenAsync(cancellationToken);
                    // give it 30 seconds before timing out
                    cmd.CommandTimeout = 30;

                    // add any parameters to prevent sql injection
                    if (parameters != null)
                        cmd.Parameters.AddRange(parameters);

                    // run the query and get how many rows were affected
                    int rowsAffected = await cmd.ExecuteNonQueryAsync(cancellationToken);
                    logger.Info($"Rows affected: {rowsAffected}");
                    // return count so i know if it worked
                    return rowsAffected;
                }
            }
            catch (Exception ex)
            {
                // log errors and rethrow so calling code can handle it
                logger.Error(ex, "ExecuteNonQueryAsync failed");
                throw;
            }
        }

        // async method for SELECT queries that return data in a DataTable
        public async Task<DataTable> ExecuteQueryAsync(string query, SqlParameter[] parameters = null, IProgress<string> progress = null, CancellationToken cancellationToken = default)
        {
            try
            {
                // log the select query
                logger.Debug($"Executing SELECT: {query}");

                // open connection and create command
                using (SqlConnection conn = new SqlConnection(_connectionString))
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    // open connection without blocking
                    await conn.OpenAsync(cancellationToken);
                    cmd.CommandTimeout = 30;

                    // add parameters if any
                    if (parameters != null)
                        cmd.Parameters.AddRange(parameters);

                    // use adapter to fill datatable with results
                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        DataTable dataTable = new DataTable();
                        // fill is synchronous so wrap it in Task.Run to keep things async
                        await Task.Run(() => adapter.Fill(dataTable), cancellationToken);
                        // log how many rows came back
                        logger.Info($"Returned {dataTable.Rows.Count} rows");
                        return dataTable;
                    }   
                }
            }
            catch (Exception ex)
            {
                // log the error and rethrow
                logger.Error(ex, "ExecuteQueryAsync failed");
                throw;
            }
        }

        // quick async test to see if database connection works
        public async Task<bool> TestConnectionAsync(CancellationToken cancellationToken = default)
        {
            try
            {
                // try to open a connection
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    await conn.OpenAsync(cancellationToken);
                    logger.Info("Database connection test: SUCCESS");
                    return true;
                }
            }
            catch (Exception ex)
            {
                // if it fails log the error and return false
                logger.Error(ex, "Database connection test: FAILED");
                return false;
            }
        }
    }
}   