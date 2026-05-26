using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Dapper;
using NLog;

namespace Databasework
{
    public class PersonRepository
    {
        private static readonly Logger logger = LogManager.GetCurrentClassLogger();
        // reference to my singleton database manager
        private readonly DatabaseManager _dbManager;

        // constructor grabs the database manager instance
        public PersonRepository()
        {
            _dbManager = DatabaseManager.Instance;
        }

        // this sets up the People table from scratch - drops old one and creates new one
        // useful when i need to reset the database or deploy to a new environment
        public async Task InitializeDatabaseAsync(IProgress<string> progress = null, 
            CancellationToken cancellationToken = default)
        {
            // report progress to the ui if progress object was passed in
            progress?.Report("Initializing database schema...");

            try
            {
                // first drop the existing table if it exists so we start clean
                string dropQuery = @"
                    IF EXISTS (SELECT * FROM sys.tables WHERE name = 'People')
                    BEGIN
                        DROP TABLE People
                    END";

                await _dbManager.ExecuteNonQueryAsync(dropQuery, null, progress, cancellationToken);
                progress?.Report("Existing table dropped");
    
                // create the People table with all the columns i need
                // Id auto increments, dates are handled by sql server
                string createQuery = @"
                    CREATE TABLE People (
                        Id INT PRIMARY KEY IDENTITY(1,1),
                        Name NVARCHAR(100) NOT NULL,
                        Birthday DATE NOT NULL,
                        Email NVARCHAR(100),
                        Phone NVARCHAR(20),
                        Address NVARCHAR(255),
                        CreatedDate DATETIME DEFAULT GETDATE(),
                        ModifiedDate DATETIME DEFAULT GETDATE()
                    )";

                await _dbManager.ExecuteNonQueryAsync(createQuery, null, progress, cancellationToken);
                progress?.Report("Database schema initialized successfully!");

                logger.Info("Database initialized successfully");
            }
            catch (Exception ex)
            {
                // log any errors and rethrow so calling code knows it failed
                logger.Error(ex, "Failed to initialize database");
                throw;
            }
        }

        // loads all people from the database or filters by search term
        // calculates age on the fly using birthday
        public async Task<DataTable> LoadRecordsAsync(string searchTerm = "", 
            IProgress<string> progress = null, CancellationToken cancellationToken = default)
        {
            // update progress bar or status label if available
            progress?.Report($"Loading records{(string.IsNullOrWhiteSpace(searchTerm) ? "" : " (filtered)")}...");

            // select all columns plus calculated age column
            // age calculation accounts for whether birthday has happened this year yet
            string query = @"
                SELECT Id, Name, Birthday, Email, Phone, Address, 
                       DATEDIFF(YEAR, Birthday, GETDATE()) - 
                       CASE WHEN DATEADD(YEAR, DATEDIFF(YEAR, Birthday, GETDATE()), Birthday) > GETDATE() 
                       THEN 1 ELSE 0 END AS Age,
                       FORMAT(CreatedDate, 'yyyy-MM-dd HH:mm') AS Created
                FROM People";

            SqlParameter[] parameters = null;

            // if user typed something in search box filter the results
            // search across name email phone and address fields
            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                query += @" WHERE Name LIKE @SearchTerm 
                           OR Email LIKE @SearchTerm 
                           OR Phone LIKE @SearchTerm 
                           OR Address LIKE @SearchTerm";

                // use parameter to prevent sql injection, % wildcards for partial matches
                parameters = new[] { new SqlParameter("@SearchTerm", $"%{searchTerm}%") };
            }

            // always sort by name so results are in alphabetical order
            query += " ORDER BY Name";

            return await _dbManager.ExecuteQueryAsync(query, parameters, progress, cancellationToken);
        }

        // adds a new person to the database
        public async Task<int> InsertAsync(Person person, IProgress<string> progress = null, 
            CancellationToken cancellationToken = default)
        {
            progress?.Report($"Saving record for {person.Name}...");

            // insert statement with parameters for all the person fields
            string query = @"INSERT INTO People (Name, Birthday, Email, Phone, Address) 
                           VALUES (@Name, @Birthday, @Email, @Phone, @Address)";

            // create parameters array - use DBNull.Value for optional fields that might be null
            var parameters = new[]
            {
                new SqlParameter("@Name", person.Name),
                new SqlParameter("@Birthday", person.Birthday),
                new SqlParameter("@Email", (object)person.Email ?? DBNull.Value),
                new SqlParameter("@Phone", (object)person.Phone ?? DBNull.Value),
                new SqlParameter("@Address", (object)person.Address ?? DBNull.Value)
            };

            // returns number of rows inserted (should be 1)
            return await _dbManager.ExecuteNonQueryAsync(query, parameters, progress, cancellationToken);
        }

        // updates an existing person record by id
        public async Task<int> UpdateAsync(Person person, IProgress<string> progress = null, 
            CancellationToken cancellationToken = default)
        {
            progress?.Report($"Updating record for {person.Name}...");

            // update all fields and set ModifiedDate to current time
            string query = @"UPDATE People 
                           SET Name = @Name, 
                               Birthday = @Birthday, 
                               Email = @Email, 
                               Phone = @Phone, 
                               Address = @Address,
                               ModifiedDate = GETDATE()
                           WHERE Id = @Id";

            // need the Id to know which record to update
            var parameters = new[]
            {
                new SqlParameter("@Id", person.Id),
                new SqlParameter("@Name", person.Name),
                new SqlParameter("@Birthday", person.Birthday),
                new SqlParameter("@Email", (object)person.Email ?? DBNull.Value),
                new SqlParameter("@Phone", (object)person.Phone ?? DBNull.Value),
                new SqlParameter("@Address", (object)person.Address ?? DBNull.Value)
            };

            // returns number of rows updated (should be 1 if record exists, 0 if not found)
            return await _dbManager.ExecuteNonQueryAsync(query, parameters, progress, cancellationToken);
        }

        // removes a person from the database by id
        public async Task<int> DeleteAsync(int id, IProgress<string> progress = null, 
            CancellationToken cancellationToken = default)
        {
            progress?.Report($"Deleting record ID: {id}...");

            // simple delete by id
            string query = "DELETE FROM People WHERE Id = @Id";
            var parameters = new[] { new SqlParameter("@Id", id) };

            // returns number of rows deleted (1 if found, 0 if not)
            return await _dbManager.ExecuteNonQueryAsync(query, parameters, progress, cancellationToken);
        }

        #region Pagination Methods

        /// <summary>
        /// Load records with pagination support
        /// </summary>
        public async Task<DataTable> LoadRecordsPagedAsync(string searchTerm, int pageSize, int offset, 
            IProgress<int> progress, CancellationToken cancellationToken)
        {
            logger.Debug($"Loading paged records: pageSize={pageSize}, offset={offset}, search='{searchTerm}'");

            var dt = new DataTable();
            dt.Columns.Add("Id", typeof(int));
            dt.Columns.Add("Name", typeof(string));
            dt.Columns.Add("Birthday", typeof(DateTime));
            dt.Columns.Add("Age", typeof(int));
            dt.Columns.Add("Email", typeof(string));
            dt.Columns.Add("Phone", typeof(string));
            dt.Columns.Add("Address", typeof(string));

            try
            {
                using (var connection = DatabaseManager.Instance.GetConnection())
                {
                    await connection.OpenAsync(cancellationToken);

                    string sql = @"
                        SELECT Id, Name, Birthday, Email, Phone, Address,
                               DATEDIFF(YEAR, Birthday, GETDATE()) - 
                               CASE WHEN (MONTH(Birthday) > MONTH(GETDATE())) OR 
                                         (MONTH(Birthday) = MONTH(GETDATE()) AND DAY(Birthday) > DAY(GETDATE())) 
                               THEN 1 ELSE 0 END AS Age
                        FROM People
                        WHERE (@SearchTerm IS NULL OR @SearchTerm = '' OR 
                               Name LIKE '%' + @SearchTerm + '%' OR
                               Email LIKE '%' + @SearchTerm + '%' OR
                               Phone LIKE '%' + @SearchTerm + '%' OR
                               Address LIKE '%' + @SearchTerm + '%')
                        ORDER BY Id
                        OFFSET @Offset ROWS
                        FETCH NEXT @PageSize ROWS ONLY";

                    var results = await connection.QueryAsync<dynamic>(sql, 
                        new { SearchTerm = searchTerm, PageSize = pageSize, Offset = offset });

                    foreach (var record in results)
                    {
                        cancellationToken.ThrowIfCancellationRequested();

                        dt.Rows.Add(
                            record.Id,
                            record.Name,
                            record.Birthday,
                            record.Age,
                            record.Email,
                            record.Phone,
                            record.Address
                        );
                    }
                }

                logger.Info($"Loaded {dt.Rows.Count} paged records");
                return dt;
            }
            catch (Exception ex)
            {
                logger.Error(ex, "Failed to load paged records");
                throw;
            }
        }

        /// <summary>
        /// Get total count of records for pagination
        /// </summary>
        public async Task<int> GetTotalRecordCountAsync(string searchTerm, 
            IProgress<int> progress, CancellationToken cancellationToken)
        {
            logger.Debug($"Getting total record count with search='{searchTerm}'");

            try
            {
                using (var connection = DatabaseManager.Instance.GetConnection())
                {
                    await connection.OpenAsync(cancellationToken);

                    string sql = @"
                        SELECT COUNT(*) 
                        FROM People
                        WHERE (@SearchTerm IS NULL OR @SearchTerm = '' OR 
                               Name LIKE '%' + @SearchTerm + '%' OR
                               Email LIKE '%' + @SearchTerm + '%' OR
                               Phone LIKE '%' + @SearchTerm + '%' OR
                               Address LIKE '%' + @SearchTerm + '%')";

                    int count = await connection.ExecuteScalarAsync<int>(sql, new { SearchTerm = searchTerm });

                    logger.Debug($"Total record count: {count}");
                    return count;
                }
            }
            catch (Exception ex)
            {
                logger.Error(ex, "Failed to get total record count");
                throw;
            }
        }

        #endregion

        #region Statistics Methods

        /// <summary>
        /// Get comprehensive statistics about the database
        /// </summary>
        public async Task<Statistics> GetStatisticsAsync()
        {
            logger.Debug("Calculating statistics");

            var stats = new Statistics();

            try
            {
                using (var connection = DatabaseManager.Instance.GetConnection())
                {
                    await connection.OpenAsync();

                    // Total records
                    stats.TotalRecords = await connection.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM People");

                    if (stats.TotalRecords == 0)
                    {
                        logger.Info("No records found for statistics");
                        return stats;
                    }

                    // Age statistics
                    string ageStatsSQL = @"
                        SELECT 
                            AVG(CAST(DATEDIFF(YEAR, Birthday, GETDATE()) - 
                                CASE WHEN (MONTH(Birthday) > MONTH(GETDATE())) OR 
                                          (MONTH(Birthday) = MONTH(GETDATE()) AND DAY(Birthday) > DAY(GETDATE())) 
                                THEN 1 ELSE 0 END AS FLOAT)) AS AvgAge,
                            MAX(DATEDIFF(YEAR, Birthday, GETDATE()) - 
                                CASE WHEN (MONTH(Birthday) > MONTH(GETDATE())) OR 
                                          (MONTH(Birthday) = MONTH(GETDATE()) AND DAY(Birthday) > DAY(GETDATE())) 
                                THEN 1 ELSE 0 END) AS MaxAge,
                            MIN(DATEDIFF(YEAR, Birthday, GETDATE()) - 
                                CASE WHEN (MONTH(Birthday) > MONTH(GETDATE())) OR 
                                          (MONTH(Birthday) = MONTH(GETDATE()) AND DAY(Birthday) > DAY(GETDATE())) 
                                THEN 1 ELSE 0 END) AS MinAge
                        FROM People";

                    var ageStats = await connection.QuerySingleAsync<dynamic>(ageStatsSQL);
                    stats.AverageAge = ageStats.AvgAge ?? 0;
                    stats.MaxAge = ageStats.MaxAge ?? 0;
                    stats.MinAge = ageStats.MinAge ?? 0;

                    // Oldest person
                    string oldestSQL = @"
                        SELECT TOP 1 Name
                        FROM People
                        ORDER BY Birthday ASC";
                    stats.OldestPersonName = await connection.ExecuteScalarAsync<string>(oldestSQL) ?? "N/A";

                    // Youngest person
                    string youngestSQL = @"
                        SELECT TOP 1 Name
                        FROM People
                        ORDER BY Birthday DESC";
                    stats.YoungestPersonName = await connection.ExecuteScalarAsync<string>(youngestSQL) ?? "N/A";

                    // Records this month
                    string thisMonthSQL = @"
                        SELECT COUNT(*)
                        FROM People
                        WHERE MONTH(Birthday) = MONTH(GETDATE()) AND YEAR(Birthday) = YEAR(GETDATE())";
                    stats.RecordsThisMonth = await connection.ExecuteScalarAsync<int>(thisMonthSQL);

                    // Records this year
                    string thisYearSQL = @"
                        SELECT COUNT(*)
                        FROM People
                        WHERE YEAR(Birthday) = YEAR(GETDATE())";
                    stats.RecordsThisYear = await connection.ExecuteScalarAsync<int>(thisYearSQL);

                    // Age distribution
                    string ageDistSQL = @"
                        SELECT 
                            CASE 
                                WHEN Age < 18 THEN '0-17'
                                WHEN Age >= 18 AND Age < 30 THEN '18-29'
                                WHEN Age >= 30 AND Age < 40 THEN '30-39'
                                WHEN Age >= 40 AND Age < 50 THEN '40-49'
                                WHEN Age >= 50 AND Age < 60 THEN '50-59'
                                WHEN Age >= 60 AND Age < 70 THEN '60-69'
                                ELSE '70+'
                            END AS AgeGroup,
                            COUNT(*) AS Count
                        FROM (
                            SELECT 
                                DATEDIFF(YEAR, Birthday, GETDATE()) - 
                                CASE WHEN (MONTH(Birthday) > MONTH(GETDATE())) OR 
                                          (MONTH(Birthday) = MONTH(GETDATE()) AND DAY(Birthday) > DAY(GETDATE())) 
                                THEN 1 ELSE 0 END AS Age
                            FROM People
                        ) AS AgeData
                        GROUP BY 
                            CASE 
                                WHEN Age < 18 THEN '0-17'
                                WHEN Age >= 18 AND Age < 30 THEN '18-29'
                                WHEN Age >= 30 AND Age < 40 THEN '30-39'
                                WHEN Age >= 40 AND Age < 50 THEN '40-49'
                                WHEN Age >= 50 AND Age < 60 THEN '50-59'
                                WHEN Age >= 60 AND Age < 70 THEN '60-69'
                                ELSE '70+'
                            END
                        ORDER BY AgeGroup";

                    var ageDistribution = await connection.QueryAsync<dynamic>(ageDistSQL);
                    foreach (var item in ageDistribution)
                    {
                        stats.AgeDistribution[item.AgeGroup] = item.Count;
                    }
                }

                logger.Info("Statistics calculated successfully");
                return stats;
            }
            catch (Exception ex)
            {
                logger.Error(ex, "Failed to calculate statistics");
                throw;
            }
        }

        #endregion

        #region Bulk Operations

        /// <summary>
        /// Bulk delete all people older than specified age
        /// </summary>
        public async Task<int> BulkDeleteOlderThanAsync(int age)
        {
            logger.Debug($"Bulk deleting people older than {age}");

            try
            {
                using (var connection = DatabaseManager.Instance.GetConnection())
                {
                    await connection.OpenAsync();

                    string sql = @"
                        DELETE FROM People
                        WHERE DATEDIFF(YEAR, Birthday, GETDATE()) - 
                              CASE WHEN (MONTH(Birthday) > MONTH(GETDATE())) OR 
                                        (MONTH(Birthday) = MONTH(GETDATE()) AND DAY(Birthday) > DAY(GETDATE())) 
                              THEN 1 ELSE 0 END > @Age";

                    int deleted = await connection.ExecuteAsync(sql, new { Age = age });

                    logger.Info($"Bulk deleted {deleted} records older than {age}");
                    return deleted;
                }
            }
            catch (Exception ex)
            {
                logger.Error(ex, $"Failed to bulk delete people older than {age}");
                throw;
            }
        }

        /// <summary>
        /// Bulk delete records by IDs
        /// </summary>
        public async Task<int> BulkDeleteByIdsAsync(IEnumerable<int> ids)
        {
            logger.Debug($"Bulk deleting {ids.Count()} records by IDs");

            try
            {
                using (var connection = DatabaseManager.Instance.GetConnection())
                {
                    await connection.OpenAsync();

                    string sql = "DELETE FROM People WHERE Id IN @Ids";
                    int deleted = await connection.ExecuteAsync(sql, new { Ids = ids });

                    logger.Info($"Bulk deleted {deleted} records");
                    return deleted;
                }
            }
            catch (Exception ex)
            {
                logger.Error(ex, "Failed to bulk delete by IDs");
                throw;
            }
        }

        /// <summary>
        /// Bulk insert multiple people records
        /// </summary>
        public async Task<int> BulkInsertAsync(IEnumerable<Person> people)
        {
            logger.Debug($"Bulk inserting {people.Count()} records");

            int count = 0;

            try
            {
                using (var connection = DatabaseManager.Instance.GetConnection())
                {
                    await connection.OpenAsync();

                    string sql = @"
                        INSERT INTO People (Name, Birthday, Email, Phone, Address)
                        VALUES (@Name, @Birthday, @Email, @Phone, @Address)";

                    foreach (var person in people)
                    {
                        await connection.ExecuteAsync(sql, person);
                        count++;
                    }
                }

                logger.Info($"Bulk inserted {count} records");
                return count;
            }
            catch (Exception ex)
            {
                logger.Error(ex, "Failed to bulk insert");
                throw;
            }
        }

        #endregion

        #region Advanced Query Methods

        /// <summary>
        /// Search with advanced filter criteria
        /// </summary>
        public async Task<DataTable> SearchAdvancedAsync(string field, string operatorType, string value)
        {
            logger.Debug($"Advanced search: {field} {operatorType} {value}");

            var dt = new DataTable();
            dt.Columns.Add("Id", typeof(int));
            dt.Columns.Add("Name", typeof(string));
            dt.Columns.Add("Birthday", typeof(DateTime));
            dt.Columns.Add("Age", typeof(int));
            dt.Columns.Add("Email", typeof(string));
            dt.Columns.Add("Phone", typeof(string));
            dt.Columns.Add("Address", typeof(string));

            try
            {
                using (var connection = DatabaseManager.Instance.GetConnection())
                {
                    await connection.OpenAsync();

                    var (whereClause, parameters) = BuildWhereClause(field, operatorType, value);

                    string sql = $@"
                SELECT Id, Name, Birthday, Email, Phone, Address,
                       DATEDIFF(YEAR, Birthday, GETDATE()) - 
                       CASE WHEN (MONTH(Birthday) > MONTH(GETDATE())) OR 
                                 (MONTH(Birthday) = MONTH(GETDATE()) AND DAY(Birthday) > DAY(GETDATE())) 
                       THEN 1 ELSE 0 END AS Age
                FROM People
                WHERE {whereClause}
                ORDER BY Id";

                    var results = await connection.QueryAsync<dynamic>(sql, parameters);

                    foreach (var record in results)
                    {
                        dt.Rows.Add(
                            record.Id,
                            record.Name,
                            record.Birthday,
                            record.Age,
                            record.Email,
                            record.Phone,
                            record.Address
                        );
                    }
                }

                logger.Info($"Advanced search returned {dt.Rows.Count} records");
                return dt;
            }
            catch (Exception ex)
            {
                logger.Error(ex, "Failed advanced search");
                throw;
            }
        }

        private (string whereClause, object parameters) BuildWhereClause(string field, string operatorType, string value)
        {
            // Validate field to prevent SQL injection
            var validFields = new[] { "Name", "Email", "Phone", "Address", "Age" };
            if (!validFields.Contains(field))
            {
                throw new ArgumentException($"Invalid field: {field}");
            }

            string whereClause;
            object parameters;

            switch (operatorType)
            {
                case "Contains":
                    whereClause = $"{field} LIKE @Value";
                    parameters = new { Value = $"%{value}%" };
                    break;

                case "Equals":
                    whereClause = $"{field} = @Value";
                    parameters = new { Value = value };
                    break;

                case "Starts With":
                    whereClause = $"{field} LIKE @Value";
                    parameters = new { Value = $"{value}%" };
                    break;

                case "Ends With":
                    whereClause = $"{field} LIKE @Value";
                    parameters = new { Value = $"%{value}" };
                    break;

                case "Greater Than":
                    if (field == "Age")
                    {
                        whereClause = @"DATEDIFF(YEAR, Birthday, GETDATE()) - 
                              CASE WHEN (MONTH(Birthday) > MONTH(GETDATE())) OR 
                                        (MONTH(Birthday) = MONTH(GETDATE()) AND DAY(Birthday) > DAY(GETDATE())) 
                              THEN 1 ELSE 0 END > @Value";
                        
                        if (!int.TryParse(value, out int ageValue))
                        {
                            throw new ArgumentException("Age must be a valid integer");
                        }
                        parameters = new { Value = ageValue };
                    }
                    else
                    {
                        whereClause = $"{field} > @Value";
                        parameters = new { Value = value };
                    }
                    break;

                case "Less Than":
                    if (field == "Age")
                    {
                        whereClause = @"DATEDIFF(YEAR, Birthday, GETDATE()) - 
                              CASE WHEN (MONTH(Birthday) > MONTH(GETDATE())) OR 
                                        (MONTH(Birthday) = MONTH(GETDATE()) AND DAY(Birthday) > DAY(GETDATE())) 
                              THEN 1 ELSE 0 END < @Value";
                        
                        if (!int.TryParse(value, out int ageValue))
                        {
                            throw new ArgumentException("Age must be a valid integer");
                        }
                        parameters = new { Value = ageValue };
                    }
                    else
                    {
                        whereClause = $"{field} < @Value";
                        parameters = new { Value = value };
                    }
                    break;

                default:
                    // Return all if operator is unknown
                    whereClause = "1=1";
                    parameters = new { };
                    break;
            }

            return (whereClause, parameters);
        }

        /// <summary>
        /// Get people with birthdays in current month
        /// </summary>
        public async Task<List<Person>> GetBirthdaysThisMonthAsync()
        {
            logger.Debug("Getting birthdays this month");

            try
            {
                using (var connection = DatabaseManager.Instance.GetConnection())
                {
                    await connection.OpenAsync();

                    string sql = @"
                        SELECT * FROM People
                        WHERE MONTH(Birthday) = MONTH(GETDATE())
                        ORDER BY DAY(Birthday)";

                    var people = await connection.QueryAsync<Person>(sql);
                    var result = people.ToList();

                    logger.Info($"Found {result.Count} birthdays this month");
                    return result;
                }
            }
            catch (Exception ex)
            {
                logger.Error(ex, "Failed to get birthdays this month");
                throw;
            }
        }

        #endregion
    }

    // simple class to represent a person with all their info
    // properties match the columns in the People table
    public class Person
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public DateTime Birthday { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Address { get; set; }
    }
}