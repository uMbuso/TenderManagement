using BCrypt.Net; using Dapper; using Microsoft.Data.Sqlite; using TenderManagementAPI.Models; using TenderManagementAPI.Models.Enums;

namespace TenderManagementAPI.Data
{
    public static class DbInitializer
    {
        public static async Task InitializeAsync(IServiceProvider sp)
        {
            using var scope = sp.CreateScope();
            var connStr = scope.ServiceProvider.GetRequiredService<IConfiguration>().GetConnectionString("DefaultConnection") ?? "Data Source=file::memory:?cache=shared";
            using var conn = new SqliteConnection(connStr);
            await conn.OpenAsync();
            var sql = @"
                CREATE TABLE IF NOT EXISTS Users (Id INTEGER PRIMARY KEY AUTOINCREMENT, Email TEXT NOT NULL UNIQUE, FullName TEXT NOT NULL, PasswordHash TEXT NOT NULL, Role TEXT NOT NULL, CreatedAt TEXT NOT NULL);
                CREATE TABLE IF NOT EXISTS TenderDocuments (Id INTEGER PRIMARY KEY AUTOINCREMENT, FileName TEXT NOT NULL, OriginalFileName TEXT NOT NULL, FilePath TEXT NOT NULL, UploadedBy INTEGER NOT NULL, UploadedAt TEXT NOT NULL);
                CREATE TABLE IF NOT EXISTS TenderSubmissions (Id INTEGER PRIMARY KEY AUTOINCREMENT, TenderDocumentId INTEGER NOT NULL, UserId INTEGER NOT NULL, TenderTitle TEXT NOT NULL, CompanyName TEXT NOT NULL, ContactPerson TEXT NOT NULL, ContactEmail TEXT NOT NULL, TenderValue REAL NOT NULL, Status INTEGER NOT NULL, Notes TEXT, CreatedAt TEXT NOT NULL, UpdatedAt TEXT NOT NULL, SubmittedAt TEXT, IsDeleted INTEGER NOT NULL DEFAULT 0);
                CREATE TABLE IF NOT EXISTS Signatures (Id INTEGER PRIMARY KEY AUTOINCREMENT, SubmissionId INTEGER NOT NULL, ImagePath TEXT NOT NULL, SignedBy INTEGER NOT NULL, SignedAt TEXT NOT NULL);
                CREATE TABLE IF NOT EXISTS SupportingImages (Id INTEGER PRIMARY KEY AUTOINCREMENT, SubmissionId INTEGER NOT NULL, ImagePath TEXT NOT NULL, UploadedAt TEXT NOT NULL);
                CREATE TABLE IF NOT EXISTS UserActivities (Id INTEGER PRIMARY KEY AUTOINCREMENT, UserId INTEGER NOT NULL, Action TEXT NOT NULL, Details TEXT, CreatedAt TEXT NOT NULL);
            ";
            await conn.ExecuteAsync(sql);
            var adminExists = await conn.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM Users WHERE Email = 'admin@tender.com'");
            if (adminExists == 0)
            {
                var adminHash = BCrypt.Net.BCrypt.HashPassword("admin123");
                var userHash = BCrypt.Net.BCrypt.HashPassword("user123");
                await conn.ExecuteAsync(@"
                    INSERT INTO Users (Email, FullName, PasswordHash, Role, CreatedAt) VALUES
                    ('admin@tender.com', 'System Admin', @AdminHash, 'Admin', @Now),
                    ('user@example.com', 'Test User', @UserHash, 'User', @Now)",
                    new { AdminHash = adminHash, UserHash = userHash, Now = DateTime.UtcNow.ToString("o") });
            }
        }
    }
}
