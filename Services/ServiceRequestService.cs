using HelpDesk.Models;
using HelpDesk.Models.ViewModels;
using HelpDesk.Repositories;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace HelpDesk.Services
{
    public class ServiceRequestService : IServiceRequestService
    {
        private readonly IServiceRequestRepository _repository;

        public ServiceRequestService(IServiceRequestRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<Category>> GetCategoriesAsync()
        {
            return await _repository.GetAllCategoriesAsync();
        }

        public async Task<ServiceRequestListViewModel> GetRequestsAsync(
            string? search, string? status, int? categoryId, string? priority, string? sortBy, int page, int pageSize = 10)
        {
            if (page < 1) page = 1;
            string normalizedSort = sortBy is "oldest" or "priority_high" or "priority_low" ? sortBy : "newest";

            var (items, totalCount) = await _repository.GetPagedRequestsAsync(
                search, status, categoryId, priority, normalizedSort, page, pageSize);

            var categories = await _repository.GetAllCategoriesAsync();
            var statusCounts = await _repository.GetStatusCountsAsync();

            return new ServiceRequestListViewModel
            {
                Requests = items,
                SearchTerm = search,
                StatusFilter = status,
                CategoryFilter = categoryId,
                PriorityFilter = priority,
                SortBy = normalizedSort,
                Categories = categories.Select(c => new SelectListItem
                {
                    Value = c.CategoryId.ToString(),
                    Text = c.CategoryName,
                    Selected = categoryId.HasValue && c.CategoryId == categoryId.Value
                }),
                OpenCount = statusCounts.GetValueOrDefault("Open"),
                InProgressCount = statusCounts.GetValueOrDefault("In Progress"),
                ResolvedCount = statusCounts.GetValueOrDefault("Resolved"),
                ClosedCount = statusCounts.GetValueOrDefault("Closed"),
                CurrentPage = page,
                TotalCount = totalCount,
                TotalPages = (int)Math.Ceiling(totalCount / (double)pageSize)
            };
        }

        public async Task<(bool Success, string Message)> CreateRequestAsync(CreateServiceRequestViewModel model)
        {
            var validPriorities = new[] { "Low", "Medium", "High" };
            if (!validPriorities.Contains(model.Priority))
            {
                return (false, "Invalid priority selected. Allowed values are Low, Medium, or High.");
            }

            if (string.IsNullOrWhiteSpace(model.Title) || model.Title.Trim().Length < 5)
            {
                return (false, "Title must be at least 5 characters long.");
            }

            // Business Rule 1: Prevent duplicate active request (same email + title while Open or In Progress)
            bool isDuplicate = await _repository.HasActiveDuplicateAsync(
                model.RequesterEmail, model.Title);

            if (isDuplicate)
            {
                return (false, "An active request (Open or In Progress) with the same title already exists for this email.");
            }

            // Business Rule 2: Auto-generate Reference Code (SR-0001)
            string lastCode = await _repository.GetLastReferenceCodeAsync();
            int nextNumber = 1;
            if (lastCode.StartsWith("SR-") && int.TryParse(lastCode.Substring(3), out int parsed))
            {
                nextNumber = parsed + 1;
            }
            string newRefCode = $"SR-{nextNumber:D4}";

            var request = new ServiceRequest
            {
                ReferenceCode = newRefCode,
                RequesterName = model.RequesterName.Trim(),
                RequesterEmail = model.RequesterEmail.Trim(),
                CategoryId = model.CategoryId,
                Title = model.Title.Trim(),
                Description = model.Description.Trim(),
                Priority = model.Priority,
                Status = "Open",
                CreatedAt = DateTime.Now
            };

            var initialHistory = new RequestStatusHistory
            {
                PreviousStatus = null,
                NewStatus = "Open",
                Note = "Service request submitted.",
                ChangedAt = DateTime.Now
            };

            await _repository.AddRequestAsync(request, initialHistory);
            return (true, $"Service request {newRefCode} created successfully.");
        }

        public async Task<ServiceRequestDetailsViewModel?> GetRequestDetailsAsync(int id)
        {
            var request = await _repository.GetByIdWithDetailsAsync(id);
            if (request == null) return null;

            return new ServiceRequestDetailsViewModel
            {
                Request = request,
                History = request.StatusHistory.OrderByDescending(h => h.ChangedAt).ToList(),
                NewStatus = request.Status,
                AllowedNextStatuses = GetAllowedNextStatuses(request.Status)
            };
        }

        public async Task<(bool Success, string Message)> ChangeStatusAsync(int requestId, string newStatus, string? note)
        {
            var request = await _repository.GetByIdWithDetailsAsync(requestId);
            if (request == null)
                return (false, "Service request not found.");

            // Business Rule 3: Validate Status Transition
            var allowedStatuses = GetAllowedNextStatuses(request.Status);
            if (!allowedStatuses.Contains(newStatus))
            {
                return (false, $"Invalid status transition from '{request.Status}' to '{newStatus}'.");
            }

            // Business Rule 4: Require resolution/closure note for Resolved or Closed
            if ((newStatus == "Resolved" || newStatus == "Closed") && string.IsNullOrWhiteSpace(note))
            {
                return (false, $"A note is mandatory when marking a request as {newStatus}.");
            }

            string previousStatus = request.Status;
            request.Status = newStatus;
            request.UpdatedAt = DateTime.Now;

            var historyEntry = new RequestStatusHistory
            {
                RequestId = request.RequestId,
                PreviousStatus = previousStatus,
                NewStatus = newStatus,
                Note = string.IsNullOrWhiteSpace(note) ? $"Status updated to {newStatus}." : note.Trim(),
                ChangedAt = DateTime.Now
            };

            await _repository.UpdateRequestStatusAsync(request, historyEntry);
            return (true, $"Status updated to {newStatus}.");
        }

        public List<string> GetAllowedNextStatuses(string currentStatus)
        {
            return currentStatus switch
            {
                "Open" => new List<string> { "In Progress", "Closed" },
                "In Progress" => new List<string> { "Resolved", "Open" },
                "Resolved" => new List<string> { "Closed", "In Progress" },
                "Closed" => new List<string>(), // Terminal state: Closed requests cannot be changed
                _ => new List<string>()
            };
        }
    }
}
