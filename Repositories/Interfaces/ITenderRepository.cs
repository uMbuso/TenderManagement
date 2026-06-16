using TenderManagementAPI.Models;
namespace TenderManagementAPI.Repositories.Interfaces
{
    public interface ITenderRepository
    {
        Task<TenderDocument> CreateDocumentAsync(TenderDocument document);
        Task<TenderDocument?> GetDocumentByIdAsync(int id);
    }
}
