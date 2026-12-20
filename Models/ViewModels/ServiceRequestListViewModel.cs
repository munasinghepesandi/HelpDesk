using Microsoft.AspNetCore.Mvc.Rendering;

namespace HelpDesk.Models.ViewModels
{
    public class ServiceRequestListViewModel
    {
        public List<ServiceRequest> Requests { get; set; } = new();
        public string? SearchTerm { get; set; }
        public string? StatusFilter { get; set; }
        public int? CategoryFilter { get; set; }
        public string? PriorityFilter { get; set; }
        public string SortBy { get; set; } = "newest";
        public IEnumerable<SelectListItem>? Categories { get; set; }

        // Live status summary counts (across all requests)
        public int OpenCount { get; set; }
        public int InProgressCount { get; set; }
        public int ResolvedCount { get; set; }
        public int ClosedCount { get; set; }
        public int AllRequestsCount => OpenCount + InProgressCount + ResolvedCount + ClosedCount;

        // Pagination
        public int CurrentPage { get; set; } = 1;
        public int TotalPages { get; set; }
        public int TotalCount { get; set; }
    }
}
