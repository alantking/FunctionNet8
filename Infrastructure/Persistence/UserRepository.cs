using Microsoft.Data.Sqlite;
using Microsoft.Extensions.Logging;


namespace Infrastructure.Persistence
{
    public class UserRepository : IUserRepository
    {
        private readonly string _dbPath;

        private readonly ILogger<UserRepository> _logger;

        public UserRepository(ILogger<UserRepository> logger)
        {
            _logger = logger;
            // Set the path to a local file-based SQLite database
            _dbPath = Path.Combine(Directory.GetCurrentDirectory(), "local.db");
        }

        public async Task AddUserAsync(string firstName, string lastName)
        {
            try
            {
                using (var connection = new SqliteConnection($"Data Source={_dbPath}"))
                {
                    await connection.OpenAsync();

                    // Create the table if it doesn't exist
                    var createTableCmd = connection.CreateCommand();
                    createTableCmd.CommandText = @"
                    CREATE TABLE IF NOT EXISTS Users (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    FirstName TEXT NOT NULL,
                    LastName TEXT NOT NULL,
                    SvgData TEXT,
                    CONSTRAINT unique_name_pair UNIQUE (FirstName, LastName)
                    );";

                    await createTableCmd.ExecuteNonQueryAsync();

                    // Insert the data into the Users table
                    var insertCmd = connection.CreateCommand();
                    insertCmd.CommandText = @"
                    INSERT INTO Users (FirstName, LastName) 
                    VALUES (@FirstName, @LastName);";
                    insertCmd.Parameters.AddWithValue("@FirstName", firstName);
                    insertCmd.Parameters.AddWithValue("@LastName", lastName);
                    await insertCmd.ExecuteNonQueryAsync();
                }
            }
            catch (SqliteException ex) when (ex.SqliteErrorCode == 19)  // Error code 19 is "constraint violation"
            {
                _logger.LogError("Duplicate FirstName and LastName combination.");
                throw new Exception("This FirstName and LastName combination already exists.");
            }
        }
        public async Task UpdateSvgDataAsync(string fullName, string svgData)
        {
            try
            {
                using (var connection = new SqliteConnection($"Data Source={_dbPath}"))
                {
                    await connection.OpenAsync();

                    var updateCmd = connection.CreateCommand();
                    updateCmd.CommandText = @"
                    UPDATE Users
                    SET SvgData = @SvgData
                    WHERE FirstName || LastName = @FullName;";

                    updateCmd.Parameters.AddWithValue("@SvgData", svgData);
                    updateCmd.Parameters.AddWithValue("@FullName", fullName);

                    int rowsAffected = await updateCmd.ExecuteNonQueryAsync();

                    if (rowsAffected == 0)
                    {
                        _logger.LogInformation("No records found with the specified FirstName and LastName.");
                    }
                    else
                    {
                        _logger.LogInformation($"Successfully updated {rowsAffected} record(s) with new SVG data.");
                    }
                }
            }
            catch (SqliteException ex)
            {
                _logger.LogError($"SQLite error: {ex.Message}");
                throw;
            }
        }
    }
}