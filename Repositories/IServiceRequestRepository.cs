using HelpDesk.Models;

namespace HelpDesk.Repositories
{
    public interface IServiceRequestRepository
    {
        Task<List<Category>> GetAllCategoriesAsync();
        Task<(List<ServiceRequest> Items, int TotalCount)> GetPagedRequestsAsync(
            string? search, string? status, int? categoryId, string? priority, string? sortBy, int page, int pageSize);
        Task<Dictionary<string, int>> GetStatusCountsAsync();
        Task<ServiceRequest?> GetByIdWithDetailsAsync(int id);
        Task<bool> HasActiveDuplicateAsync(string email, string title);
        Task<string> GetLastReferenceCodeAsync();
        Task AddRequestAsync(ServiceRequest request, RequestStatusHistory initialHistory);
        Task UpdateRequestStatusAsync(ServiceRequest request, RequestStatusHistory historyEntry);
    }
}
