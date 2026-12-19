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
        public IEnumerable<SelectListItem>? Categories { get; set; }

        // Pagination
        public int CurrentPage { get; set; } = 1;
        public int TotalPages { get; set; }
        public int TotalCount { get; set; }
    }
}
