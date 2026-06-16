using Dapper; using TenderManagementAPI.Data; using TenderManagementAPI.Models; using TenderManagementAPI.Repositories.Interfaces;
namespace TenderManagementAPI.Repositories
{
    public class TenderRepository : ITenderRepository
    {
        private readonly SqliteDbContext _context;
        public TenderRepository(SqliteDbContext context) => _context = context;
        public async Task<TenderDocument> CreateDocumentAsync(TenderDocument doc)
        {
            using var conn = _context.CreateConnection();
            var sql = "INSERT INTO TenderDocuments (FileName, OriginalFileName, FilePath, UploadedBy, UploadedAt) VALUES (@FileName, @OriginalFileName, @FilePath, @UploadedBy, @UploadedAt); SELECT last_insert_rowid();";
            var id = await conn.ExecuteScalarAsync<int>(sql, doc);
            doc.Id = id;
            return doc;
        }
        public async Task<TenderDocument?> GetDocumentByIdAsync(int id)
        {
            using var conn = _context.CreateConnection();
            return await conn.QueryFirstOrDefaultAsync<TenderDocument>("SELECT * FROM TenderDocuments WHERE Id = @Id", new { Id = id });
        }
    }
}
