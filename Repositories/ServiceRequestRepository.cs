using HelpDesk.Data;
using HelpDesk.Models;
using Microsoft.EntityFrameworkCore;

namespace HelpDesk.Repositories
{
    public class ServiceRequestRepository : IServiceRequestRepository
    {
        private readonly AppDbContext _context;

        public ServiceRequestRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Category>> GetAllCategoriesAsync()
        {
            return await _context.Categories.OrderBy(c => c.CategoryName).ToListAsync();
        }

        public async Task<(List<ServiceRequest> Items, int TotalCount)> GetPagedRequestsAsync(
            string? search, string? status, int? categoryId, string? priority, string? sortBy, int page, int pageSize)
        {
            var query = _context.ServiceRequests
                .Include(sr => sr.Category)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                search = search.Trim().ToLower();
                query = query.Where(sr =>
                    sr.ReferenceCode.ToLower().Contains(search) ||
                    sr.Title.ToLower().Contains(search) ||
                    sr.RequesterName.ToLower().Contains(search) ||
                    sr.RequesterEmail.ToLower().Contains(search));
            }

            if (!string.IsNullOrWhiteSpace(status))
                query = query.Where(sr => sr.Status == status);

            if (categoryId.HasValue && categoryId.Value > 0)
                query = query.Where(sr => sr.CategoryId == categoryId.Value);

            if (!string.IsNullOrWhiteSpace(priority))
                query = query.Where(sr => sr.Priority == priority);

            int totalCount = await query.CountAsync();

            query = sortBy switch
            {
                "oldest" => query.OrderBy(sr => sr.CreatedAt),
                "priority_high" => query
                    .OrderBy(sr => sr.Priority == "High" ? 1 : sr.Priority == "Medium" ? 2 : 3)
                    .ThenByDescending(sr => sr.CreatedAt),
                "priority_low" => query
                    .OrderBy(sr => sr.Priority == "Low" ? 1 : sr.Priority == "Medium" ? 2 : 3)
                    .ThenByDescending(sr => sr.CreatedAt),
                _ => query.OrderByDescending(sr => sr.CreatedAt)
            };

            var items = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (items, totalCount);
        }

        public async Task<Dictionary<string, int>> GetStatusCountsAsync()
        {
            return await _context.ServiceRequests
                .GroupBy(sr => sr.Status)
                .Select(g => new { Status = g.Key, Count = g.Count() })
                .ToDictionaryAsync(x => x.Status, x => x.Count);
        }

        public async Task<ServiceRequest?> GetByIdWithDetailsAsync(int id)
        {
            return await _context.ServiceRequests
                .Include(sr => sr.Category)
                .Include(sr => sr.StatusHistory.OrderByDescending(h => h.ChangedAt))
                .FirstOrDefaultAsync(sr => sr.RequestId == id);
        }

        public async Task<bool> HasActiveDuplicateAsync(string email, string title)
        {
            string normalizedEmail = email.Trim().ToLower();
            string normalizedTitle = title.Trim().ToLower();

            return await _context.ServiceRequests.AnyAsync(sr =>
                sr.RequesterEmail.ToLower() == normalizedEmail &&
                sr.Title.ToLower() == normalizedTitle &&
                (sr.Status == "Open" || sr.Status == "In Progress"));
        }

        public async Task<string> GetLastReferenceCodeAsync()
        {
            var lastRequest = await _context.ServiceRequests
                .OrderByDescending(sr => sr.RequestId)
                .FirstOrDefaultAsync();

            return lastRequest?.ReferenceCode ?? "SR-0000";
        }

        public async Task AddRequestAsync(ServiceRequest request, RequestStatusHistory initialHistory)
        {
            request.StatusHistory.Add(initialHistory);
            _context.ServiceRequests.Add(request);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateRequestStatusAsync(ServiceRequest request, RequestStatusHistory historyEntry)
        {
            _context.RequestStatusHistories.Add(historyEntry);
            await _context.SaveChangesAsync();
        }
    }
}
