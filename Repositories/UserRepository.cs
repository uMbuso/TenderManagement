using Dapper; using TenderManagementAPI.Data; using TenderManagementAPI.Models; using TenderManagementAPI.Repositories.Interfaces;
namespace TenderManagementAPI.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly SqliteDbContext _context;
        public UserRepository(SqliteDbContext context) => _context = context;
        public async Task<User?> GetByEmailAsync(string email)
        {
            using var conn = _context.CreateConnection();
            return await conn.QueryFirstOrDefaultAsync<User>("SELECT * FROM Users WHERE Email = @Email", new { Email = email });
        }
        public async Task<User> CreateAsync(User user)
        {
            using var conn = _context.CreateConnection();
            var sql = "INSERT INTO Users (Email, FullName, PasswordHash, Role, CreatedAt) VALUES (@Email, @FullName, @PasswordHash, @Role, @CreatedAt); SELECT last_insert_rowid();";
            var id = await conn.ExecuteScalarAsync<int>(sql, user);
            user.Id = id;
            return user;
        }
        public async Task<User?> GetByIdAsync(int id)
        {
            using var conn = _context.CreateConnection();
            return await conn.QueryFirstOrDefaultAsync<User>("SELECT * FROM Users WHERE Id = @Id", new { Id = id });
        }
    }
}
