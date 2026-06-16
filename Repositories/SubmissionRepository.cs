using Dapper; using TenderManagementAPI.Data; using TenderManagementAPI.Models; using TenderManagementAPI.Models.Enums; using TenderManagementAPI.Repositories.Interfaces;
namespace TenderManagementAPI.Repositories
{
    public class SubmissionRepository : ISubmissionRepository
    {
        private readonly SqliteDbContext _context;
        public SubmissionRepository(SqliteDbContext context) => _context = context;
        public async Task<TenderSubmission> CreateAsync(TenderSubmission sub)
        {
            using var conn = _context.CreateConnection();
            var sql = @"INSERT INTO TenderSubmissions (TenderDocumentId, UserId, TenderTitle, CompanyName, ContactPerson, ContactEmail, TenderValue, Status, Notes, CreatedAt, UpdatedAt, SubmittedAt, IsDeleted) VALUES (@TenderDocumentId, @UserId, @TenderTitle, @CompanyName, @ContactPerson, @ContactEmail, @TenderValue, @Status, @Notes, @CreatedAt, @UpdatedAt, @SubmittedAt, @IsDeleted); SELECT last_insert_rowid();";
            var id = await conn.ExecuteScalarAsync<int>(sql, sub);
            sub.Id = id;
            return sub;
        }
        public async Task<TenderSubmission?> GetByIdAsync(int id)
        {
            using var conn = _context.CreateConnection();
            return await conn.QueryFirstOrDefaultAsync<TenderSubmission>("SELECT * FROM TenderSubmissions WHERE Id = @Id AND IsDeleted = 0", new { Id = id });
        }
        public async Task<TenderSubmission?> GetByIdAndUserAsync(int id, int userId)
        {
            using var conn = _context.CreateConnection();
            return await conn.QueryFirstOrDefaultAsync<TenderSubmission>("SELECT * FROM TenderSubmissions WHERE Id = @Id AND UserId = @UserId AND IsDeleted = 0", new { Id = id, UserId = userId });
        }
        public async Task<bool> UpdateAsync(TenderSubmission sub)
        {
            using var conn = _context.CreateConnection();
            var sql = @"UPDATE TenderSubmissions SET TenderTitle=@TenderTitle, CompanyName=@CompanyName, ContactPerson=@ContactPerson, ContactEmail=@ContactEmail, TenderValue=@TenderValue, Notes=@Notes, UpdatedAt=@UpdatedAt WHERE Id=@Id";
            return await conn.ExecuteAsync(sql, sub) > 0;
        }
        public async Task<bool> UpdateStatusAsync(int id, SubmissionStatus status, DateTime? submittedAt = null)
        {
            using var conn = _context.CreateConnection();
            return await conn.ExecuteAsync("UPDATE TenderSubmissions SET Status=@Status, SubmittedAt=@SubmittedAt, UpdatedAt=@UpdatedAt WHERE Id=@Id", new { Id = id, Status = status, SubmittedAt = submittedAt?.ToString("o"), UpdatedAt = DateTime.UtcNow.ToString("o") }) > 0;
        }
        public async Task<bool> SoftDeleteAsync(int id)
        {
            using var conn = _context.CreateConnection();
            return await conn.ExecuteAsync("UPDATE TenderSubmissions SET IsDeleted=1, UpdatedAt=@UpdatedAt WHERE Id=@Id", new { Id = id, UpdatedAt = DateTime.UtcNow.ToString("o") }) > 0;
        }
        public async Task<IEnumerable<TenderSubmission>> GetUserDraftsAsync(int userId)
        {
            using var conn = _context.CreateConnection();
            return await conn.QueryAsync<TenderSubmission>("SELECT * FROM TenderSubmissions WHERE UserId=@UserId AND Status IN (1,2) AND IsDeleted=0", new { UserId = userId });
        }
        public async Task<IEnumerable<TenderSubmission>> GetUserCompletedAsync(int userId)
        {
            using var conn = _context.CreateConnection();
            return await conn.QueryAsync<TenderSubmission>("SELECT * FROM TenderSubmissions WHERE UserId=@UserId AND Status>=3 AND IsDeleted=0", new { UserId = userId });
        }
        public async Task<int> AddSupportingImageAsync(SupportingImage img)
        {
            using var conn = _context.CreateConnection();
            var sql = "INSERT INTO SupportingImages (SubmissionId, ImagePath, UploadedAt) VALUES (@SubmissionId, @ImagePath, @UploadedAt); SELECT last_insert_rowid();";
            return await conn.ExecuteScalarAsync<int>(sql, img);
        }
        public async Task<IEnumerable<SupportingImage>> GetSupportingImagesAsync(int submissionId)
        {
            using var conn = _context.CreateConnection();
            return await conn.QueryAsync<SupportingImage>("SELECT * FROM SupportingImages WHERE SubmissionId=@SubmissionId", new { SubmissionId = submissionId });
        }
        public async Task<Signature?> GetSignatureAsync(int submissionId)
        {
            using var conn = _context.CreateConnection();
            return await conn.QueryFirstOrDefaultAsync<Signature>("SELECT * FROM Signatures WHERE SubmissionId=@SubmissionId", new { SubmissionId = submissionId });
        }
        public async Task<int> AddSignatureAsync(Signature sig)
        {
            using var conn = _context.CreateConnection();
            var sql = "INSERT INTO Signatures (SubmissionId, ImagePath, SignedBy, SignedAt) VALUES (@SubmissionId, @ImagePath, @SignedBy, @SignedAt); SELECT last_insert_rowid();";
            return await conn.ExecuteScalarAsync<int>(sql, sig);
        }
        public async Task<bool> HasSignatureAsync(int submissionId)
        {
            using var conn = _context.CreateConnection();
            var cnt = await conn.ExecuteScalarAsync<int>("SELECT COUNT(1) FROM Signatures WHERE SubmissionId=@SubmissionId", new { SubmissionId = submissionId });
            return cnt > 0;
        }
        public async Task LogActivityAsync(UserActivity activity)
        {
            using var conn = _context.CreateConnection();
            await conn.ExecuteAsync("INSERT INTO UserActivities (UserId, Action, Details, CreatedAt) VALUES (@UserId, @Action, @Details, @CreatedAt)", activity);
        }
        public async Task<Dictionary<SubmissionStatus, int>> GetStatusCountsForUserAsync(int userId)
        {
            using var conn = _context.CreateConnection();
            var rows = await conn.QueryAsync<(SubmissionStatus Status, int Count)>("SELECT Status, COUNT(*) as Count FROM TenderSubmissions WHERE UserId=@UserId AND IsDeleted=0 GROUP BY Status", new { UserId = userId });
            return rows.ToDictionary(x => x.Status, x => x.Count);
        }
        public async Task<IEnumerable<TenderSubmission>> GetFilteredSubmissionsAsync(int userId, SubmissionStatus? status, string? search, int page, int pageSize)
        {
            using var conn = _context.CreateConnection();
            var sql = @"SELECT * FROM TenderSubmissions WHERE UserId=@UserId AND IsDeleted=0 AND (@Status IS NULL OR Status=@Status) AND (@Search IS NULL OR TenderTitle LIKE @Search OR CompanyName LIKE @Search) ORDER BY UpdatedAt DESC LIMIT @Offset, @PageSize";
            var offset = (page - 1) * pageSize;
            var sp = search != null ? $"%{search}%" : null;
            return await conn.QueryAsync<TenderSubmission>(sql, new { UserId = userId, Status = status, Search = sp, Offset = offset, PageSize = pageSize });
        }
        public async Task<int> GetFilteredCountAsync(int userId, SubmissionStatus? status, string? search)
        {
            using var conn = _context.CreateConnection();
            var sql = @"SELECT COUNT(*) FROM TenderSubmissions WHERE UserId=@UserId AND IsDeleted=0 AND (@Status IS NULL OR Status=@Status) AND (@Search IS NULL OR TenderTitle LIKE @Search OR CompanyName LIKE @Search)";
            var sp = search != null ? $"%{search}%" : null;
            return await conn.ExecuteScalarAsync<int>(sql, new { UserId = userId, Status = status, Search = sp });
        }
    }
}
