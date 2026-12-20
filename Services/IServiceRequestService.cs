using HelpDesk.Models;
using HelpDesk.Models.ViewModels;

namespace HelpDesk.Services
{
    public interface IServiceRequestService
    {
        Task<List<Category>> GetCategoriesAsync();
        Task<ServiceRequestListViewModel> GetRequestsAsync(
            string? search, string? status, int? categoryId, string? priority, string? sortBy, int page, int pageSize = 10);
        Task<(bool Success, string Message)> CreateRequestAsync(CreateServiceRequestViewModel model);
        Task<ServiceRequestDetailsViewModel?> GetRequestDetailsAsync(int id);
        Task<(bool Success, string Message)> ChangeStatusAsync(int requestId, string newStatus, string? note);
        List<string> GetAllowedNextStatuses(string currentStatus);
    }
}
