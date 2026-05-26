using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using NLog;
using Databasework.Models;

namespace Databasework.Data
{
    /// <summary>
    /// Entity Framework Core repository for Person entities
    /// Replaces the Dapper-based PersonRepository with EF Core implementation
    /// </summary>
    public class PersonEFRepository
    {
        private static readonly Logger logger = LogManager.GetCurrentClassLogger();
        // Don't keep a single context - create new ones as needed

        public PersonEFRepository()
        {
            logger.Debug("PersonEFRepository initialized");
        }

        #region Database Initialization

        /// <summary>
        /// Initialize database - ensures database is created and migrations are applied
        /// </summary>
        public async Task InitializeDatabaseAsync(IProgress<string> progress = null,
            CancellationToken cancellationToken = default)
        {
            progress?.Report("Initializing Entity Framework Core database...");
            logger.Info("Starting database initialization");

            try
            {
                // Add 30 second timeout
                using (var timeoutCts = new CancellationTokenSource(TimeSpan.FromSeconds(30)))
                using (var linkedCts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken, timeoutCts.Token))
                {
                    await Task.Run(async () =>
                    {
                        using (var context = new AppDbContext())
                        {
                            progress?.Report("Applying database migrations...");
                            logger.Debug("Calling MigrateAsync...");

                            // Apply all pending migrations (replaces EnsureCreatedAsync)
                            await context.Database.MigrateAsync(linkedCts.Token);

                            logger.Info("✓ Database migrations applied successfully");
                            progress?.Report("Database up to date!");
                        }
                    }, linkedCts.Token);
                }

                progress?.Report("Initialization complete!");
                logger.Info("Database initialization complete");
            }
            catch (OperationCanceledException)
            {
                logger.Error("Database initialization timed out after 30 seconds");
                progress?.Report("Timeout - operation took too long");
                throw new TimeoutException("Database initialization timed out. Check your connection.");
            }
            catch (Exception ex)
            {
                logger.Error(ex, "Database initialization failed");
                logger.Error($"Error: {ex.Message}");
                progress?.Report($"Error: {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// Test database connection
        /// </summary>
        public async Task<bool> TestConnectionAsync()
        {
            try
            {
                logger.Debug("Testing database connection");
                using (var context = new AppDbContext())
                {
                    return await context.Database.CanConnectAsync();
                }
            }
            catch (Exception ex)
            {
                logger.Error(ex, "Connection test failed");
                return false;
            }
        }

        #endregion

        #region CRUD Operations

        /// <summary>
        /// Get all people from database
        /// </summary>
        public async Task<DataTable> GetAllPeopleAsync()
        {
            logger.Debug("Fetching all people");

            try
            {
                using (var context = new AppDbContext())
                {
                    var people = await context.People
                        .OrderBy(p => p.Name)
                        .ToListAsync();

                    logger.Info($"Retrieved {people.Count} records");
                    return ConvertToDataTable(people);
                }
            }
            catch (Exception ex)
            {
                logger.Error(ex, "Failed to fetch people");
                throw;
            }
        }

        /// <summary>
        /// Get people with pagination
        /// </summary>
        public async Task<DataTable> GetPeoplePaginatedAsync(int page, int pageSize)
        {
            logger.Debug($"Fetching page {page} with {pageSize} records per page");

            try
            {
                using (var context = new AppDbContext())
                {
                    var people = await context.People
                        .OrderBy(p => p.Name)
                        .Skip((page - 1) * pageSize)
                        .Take(pageSize)
                        .ToListAsync();

                    logger.Info($"Retrieved page {page} with {people.Count} records");
                    return ConvertToDataTable(people);
                }
            }
            catch (Exception ex)
            {
                logger.Error(ex, "Failed to fetch paginated people");
                throw;
            }
        }

        /// <summary>
        /// Get total count of people
        /// </summary>
        public async Task<int> GetTotalCountAsync()
        {
            try
            {
                using (var context = new AppDbContext())
                {
                    return await context.People.CountAsync();
                }
            }
            catch (Exception ex)
            {
                logger.Error(ex, "Failed to get count");
                throw;
            }
        }

        /// <summary>
        /// Add new person
        /// </summary>
        public async Task<int> AddPersonAsync(string name, DateTime birthday, string email, string phone, string address)
        {
            logger.Debug($"Adding new person: {name}");

            try
            {
                var person = new Models.Person
                {
                    Name = name,
                    Birthday = birthday,
                    Email = email,
                    Phone = phone,
                    Address = address,
                    CreatedDate = DateTime.Now
                };

                using (var context = new AppDbContext())
                {
                    context.People.Add(person);
                    await context.SaveChangesAsync();
                }

                logger.Info($"Person added successfully with ID: {person.Id}");
                return person.Id;
            }
            catch (Exception ex)
            {
                logger.Error(ex, $"Failed to add person: {name}");
                throw;
            }
        }

        /// <summary>
        /// Update existing person
        /// </summary>
        public async Task<int> UpdatePersonAsync(int id, string name, DateTime birthday, string email, string phone, string address)
        {
            logger.Debug($"Updating person ID: {id}");

            try
            {
                using (var context = new AppDbContext())
                {
                    var person = await context.People.FindAsync(id);
                    if (person == null)
                    {
                        logger.Warn($"Person with ID {id} not found");
                        return 0;
                    }

                    person.Name = name;
                    person.Birthday = birthday;
                    person.Email = email;
                    person.Phone = phone;
                    person.Address = address;
                    person.ModifiedDate = DateTime.Now;

                    await context.SaveChangesAsync();

                    logger.Info($"Person ID {id} updated successfully");
                    return 1;
                }
            }
            catch (Exception ex)
            {
                logger.Error(ex, $"Failed to update person ID: {id}");
                throw;
            }
        }

        /// <summary>
        /// Delete person by ID
        /// </summary>
        public async Task<int> DeletePersonAsync(int id)
        {
            logger.Debug($"Deleting person ID: {id}");

            try
            {
                using (var context = new AppDbContext())
                {
                    var person = await context.People.FindAsync(id);
                    if (person == null)
                    {
                        logger.Warn($"Person with ID {id} not found");
                        return 0;
                    }

                    context.People.Remove(person);
                    await context.SaveChangesAsync();

                    logger.Info($"Person ID {id} deleted successfully");
                    return 1;
                }
            }
            catch (Exception ex)
            {
                logger.Error(ex, $"Failed to delete person ID: {id}");
                throw;
            }
        }

        #endregion

        #region Search Operations

        /// <summary>
        /// Search people by term (searches Name, Email, Phone)
        /// </summary>
        public async Task<DataTable> SearchPeopleAsync(string searchTerm)
        {
            logger.Debug($"Searching for: {searchTerm}");

            try
            {
                using (var context = new AppDbContext())
                {
                    var query = context.People.AsQueryable();

                    if (!string.IsNullOrWhiteSpace(searchTerm))
                    {
                        searchTerm = searchTerm.ToLower();
                        query = query.Where(p =>
                            p.Name.ToLower().Contains(searchTerm) ||
                            (p.Email != null && p.Email.ToLower().Contains(searchTerm)) ||
                            (p.Phone != null && p.Phone.Contains(searchTerm)));
                    }

                    var results = await query.OrderBy(p => p.Name).ToListAsync();

                    logger.Info($"Search returned {results.Count} results");
                    return ConvertToDataTable(results);
                }
            }
            catch (Exception ex)
            {
                logger.Error(ex, "Search failed");
                throw;
            }
        }

        /// <summary>
        /// Advanced search with field, operator, and value
        /// </summary>
        public async Task<DataTable> SearchAdvancedAsync(string field, string operatorType, string value)
        {
            logger.Debug($"Advanced search: {field} {operatorType} {value}");

            try
            {
                using (var context = new AppDbContext())
                {
                    var query = context.People.AsQueryable();

                    switch (field.ToLower())
                    {
                        case "name":
                            query = ApplyStringFilter(query, p => p.Name, operatorType, value);
                            break;
                        case "email":
                            query = ApplyStringFilter(query, p => p.Email, operatorType, value);
                            break;
                        case "phone":
                            query = ApplyStringFilter(query, p => p.Phone, operatorType, value);
                            break;
                        case "address":
                            query = ApplyStringFilter(query, p => p.Address, operatorType, value);
                            break;
                        case "age":
                            if (int.TryParse(value, out int ageValue))
                            {
                                var today = DateTime.Today;
                                var birthYear = today.Year - ageValue;
                                var minBirthday = new DateTime(birthYear - 1, 1, 1);
                                var maxBirthday = new DateTime(birthYear + 1, 12, 31);

                                if (operatorType == "Greater Than")
                                    query = query.Where(p => p.Birthday < maxBirthday.AddYears(-1));
                                else if (operatorType == "Less Than")
                                    query = query.Where(p => p.Birthday > minBirthday.AddYears(1));
                                else
                                    query = query.Where(p => p.Birthday >= minBirthday && p.Birthday <= maxBirthday);
                            }
                            break;
                    }

                    var results = await query.OrderBy(p => p.Name).ToListAsync();
                    logger.Info($"Advanced search returned {results.Count} results");
                    return ConvertToDataTable(results);
                }
            }
            catch (Exception ex)
            {
                logger.Error(ex, "Advanced search failed");
                throw;
            }
        }

        private IQueryable<Models.Person> ApplyStringFilter(
            IQueryable<Models.Person> query,
            System.Linq.Expressions.Expression<Func<Models.Person, string>> selector,
            string operatorType,
            string value)
        {
            switch (operatorType)
            {
                case "Contains":
                    return query.Where(BuildContainsExpression(selector, value));
                case "Equals":
                    return query.Where(BuildEqualsExpression(selector, value));
                case "Starts With":
                    return query.Where(BuildStartsWithExpression(selector, value));
                case "Ends With":
                    return query.Where(BuildEndsWithExpression(selector, value));
                default:
                    return query;
            }
        }

        private System.Linq.Expressions.Expression<Func<Models.Person, bool>> BuildContainsExpression(
            System.Linq.Expressions.Expression<Func<Models.Person, string>> selector, string value)
        {
            var parameter = selector.Parameters[0];
            var property = selector.Body;
            var valueExpression = System.Linq.Expressions.Expression.Constant(value.ToLower());
            var toLowerMethod = typeof(string).GetMethod("ToLower", Type.EmptyTypes);
            var containsMethod = typeof(string).GetMethod("Contains", new[] { typeof(string) });

            var toLowerCall = System.Linq.Expressions.Expression.Call(property, toLowerMethod);
            var containsCall = System.Linq.Expressions.Expression.Call(toLowerCall, containsMethod, valueExpression);

            return System.Linq.Expressions.Expression.Lambda<Func<Models.Person, bool>>(containsCall, parameter);
        }

        private System.Linq.Expressions.Expression<Func<Models.Person, bool>> BuildEqualsExpression(
            System.Linq.Expressions.Expression<Func<Models.Person, string>> selector, string value)
        {
            var parameter = selector.Parameters[0];
            var property = selector.Body;
            var valueExpression = System.Linq.Expressions.Expression.Constant(value);
            var equalsCall = System.Linq.Expressions.Expression.Equal(property, valueExpression);

            return System.Linq.Expressions.Expression.Lambda<Func<Models.Person, bool>>(equalsCall, parameter);
        }

        private System.Linq.Expressions.Expression<Func<Models.Person, bool>> BuildStartsWithExpression(
            System.Linq.Expressions.Expression<Func<Models.Person, string>> selector, string value)
        {
            var parameter = selector.Parameters[0];
            var property = selector.Body;
            var valueExpression = System.Linq.Expressions.Expression.Constant(value);
            var startsWithMethod = typeof(string).GetMethod("StartsWith", new[] { typeof(string) });
            var startsWithCall = System.Linq.Expressions.Expression.Call(property, startsWithMethod, valueExpression);

            return System.Linq.Expressions.Expression.Lambda<Func<Models.Person, bool>>(startsWithCall, parameter);
        }

        private System.Linq.Expressions.Expression<Func<Models.Person, bool>> BuildEndsWithExpression(
            System.Linq.Expressions.Expression<Func<Models.Person, string>> selector, string value)
        {
            var parameter = selector.Parameters[0];
            var property = selector.Body;
            var valueExpression = System.Linq.Expressions.Expression.Constant(value);
            var endsWithMethod = typeof(string).GetMethod("EndsWith", new[] { typeof(string) });
            var endsWithCall = System.Linq.Expressions.Expression.Call(property, endsWithMethod, valueExpression);

            return System.Linq.Expressions.Expression.Lambda<Func<Models.Person, bool>>(endsWithCall, parameter);
        }

        #endregion

        #region Statistics

        /// <summary>
        /// Get comprehensive statistics
        /// </summary>
        public async Task<DatabaseStatistics> GetStatisticsAsync()
        {
            logger.Debug("Calculating statistics");

            try
            {
                var stats = new DatabaseStatistics();
                using (var context = new AppDbContext())
                {
                    var people = await context.People.ToListAsync();

                    if (!people.Any())
                    {
                        logger.Info("No records found for statistics");
                        return stats;
                    }

                    stats.TotalRecords = people.Count;

                    // Calculate ages
                    var ages = people.Select(p => CalculateAge(p.Birthday)).ToList();
                    stats.AverageAge = ages.Average();

                    // Find oldest and youngest
                    var oldest = people.OrderBy(p => p.Birthday).First();
                    stats.OldestPerson = oldest.Name;
                    stats.OldestAge = CalculateAge(oldest.Birthday);

                    var youngest = people.OrderByDescending(p => p.Birthday).First();
                    stats.YoungestPerson = youngest.Name;
                    stats.YoungestAge = CalculateAge(youngest.Birthday);

                    // Records this month/year
                    var now = DateTime.Now;
                    stats.RecordsThisMonth = people.Count(p => p.Birthday.Month == now.Month && p.Birthday.Year == now.Year);
                    stats.RecordsThisYear = people.Count(p => p.Birthday.Year == now.Year);

                    // Age distribution
                    foreach (var person in people)
                    {
                        var age = CalculateAge(person.Birthday);
                        string ageGroup;

                        if (age < 18) ageGroup = "0-17";
                        else if (age < 30) ageGroup = "18-29";
                        else if (age < 40) ageGroup = "30-39";
                        else if (age < 50) ageGroup = "40-49";
                        else if (age < 60) ageGroup = "50-59";
                        else if (age < 70) ageGroup = "60-69";
                        else ageGroup = "70+";

                        if (stats.AgeDistribution.ContainsKey(ageGroup))
                            stats.AgeDistribution[ageGroup]++;
                        else
                            stats.AgeDistribution[ageGroup] = 1;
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

        private int CalculateAge(DateTime birthday)
        {
            var today = DateTime.Today;
            var age = today.Year - birthday.Year;
            if (birthday.Date > today.AddYears(-age)) age--;
            return age;
        }

        #endregion

        #region Bulk Operations

        /// <summary>
        /// Bulk delete people older than specified age
        /// </summary>
        public async Task<int> BulkDeleteOlderThanAsync(int age)
        {
            logger.Debug($"Bulk deleting people older than {age}");

            try
            {
                using (var context = new AppDbContext())
                {
                    var cutoffDate = DateTime.Today.AddYears(-age);
                    var peopleToDelete = await context.People
                        .Where(p => p.Birthday < cutoffDate)
                        .ToListAsync();

                    context.People.RemoveRange(peopleToDelete);
                    await context.SaveChangesAsync();

                    logger.Info($"Bulk deleted {peopleToDelete.Count} records");
                    return peopleToDelete.Count;
                }
            }
            catch (Exception ex)
            {
                logger.Error(ex, $"Failed to bulk delete people older than {age}");
                throw;
            }
        }

        /// <summary>
        /// Bulk insert people
        /// </summary>
        public async Task<int> BulkInsertAsync(IEnumerable<Models.Person> people)
        {
            logger.Debug($"Bulk inserting {people.Count()} records");

            try
            {
                using (var context = new AppDbContext())
                {
                    foreach (var person in people)
                    {
                        person.CreatedDate = DateTime.Now;
                    }

                    await context.People.AddRangeAsync(people);
                    await context.SaveChangesAsync();

                    logger.Info($"Bulk inserted {people.Count()} records");
                    return people.Count();
                }
            }
            catch (Exception ex)
            {
                logger.Error(ex, "Bulk insert failed");
                throw;
            }
        }

        #endregion

        #region Helper Methods

        /// <summary>
        /// Convert List of Person to DataTable for DataGridView binding
        /// </summary>
        private DataTable ConvertToDataTable(List<Models.Person> people)
        {
            var dt = new DataTable();
            dt.Columns.Add("Id", typeof(int));
            dt.Columns.Add("Name", typeof(string));
            dt.Columns.Add("Birthday", typeof(DateTime));
            dt.Columns.Add("Age", typeof(int));
            dt.Columns.Add("Email", typeof(string));
            dt.Columns.Add("Phone", typeof(string));
            dt.Columns.Add("Address", typeof(string));

            foreach (var person in people)
            {
                dt.Rows.Add(
                    person.Id,
                    person.Name,
                    person.Birthday,
                    person.Age,
                    person.Email ?? "",
                    person.Phone ?? "",
                    person.Address ?? ""
                );
            }

            return dt;
        }

        #endregion
    }

    /// <summary>
    /// Statistics data class
    /// </summary>
    public class DatabaseStatistics
    {
        public int TotalRecords { get; set; }
        public double AverageAge { get; set; }
        public string OldestPerson { get; set; }
        public int OldestAge { get; set; }
        public string YoungestPerson { get; set; }
        public int YoungestAge { get; set; }
        public int RecordsThisMonth { get; set; }
        public int RecordsThisYear { get; set; }
        public Dictionary<string, int> AgeDistribution { get; set; } = new Dictionary<string, int>();
    }
}