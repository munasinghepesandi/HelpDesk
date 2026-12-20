using HelpDesk.Models.ViewModels;
using HelpDesk.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace HelpDesk.Controllers
{
    public class ServiceRequestsController : Controller
    {
        private readonly IServiceRequestService _service;

        public ServiceRequestsController(IServiceRequestService service)
        {
            _service = service;
        }

        // GET: /ServiceRequests
        public async Task<IActionResult> Index(
            string? search, string? status, int? categoryId, string? priority, string? sortBy = "newest", int page = 1)
        {
            var viewModel = await _service.GetRequestsAsync(search, status, categoryId, priority, sortBy, page, 10);
            return View(viewModel);
        }

        // GET: /ServiceRequests/Create
        public async Task<IActionResult> Create()
        {
            var categories = await _service.GetCategoriesAsync();
            var viewModel = new CreateServiceRequestViewModel
            {
                Categories = categories.Select(c => new SelectListItem
                {
                    Value = c.CategoryId.ToString(),
                    Text = c.CategoryName
                })
            };
            return View(viewModel);
        }

        // POST: /ServiceRequests/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateServiceRequestViewModel model)
        {
            if (ModelState.IsValid)
            {
                var (success, message) = await _service.CreateRequestAsync(model);
                if (success)
                {
                    TempData["SuccessMessage"] = message;
                    return RedirectToAction(nameof(Index));
                }
                ModelState.AddModelError(string.Empty, message);
            }

            var categories = await _service.GetCategoriesAsync();
            model.Categories = categories.Select(c => new SelectListItem
            {
                Value = c.CategoryId.ToString(),
                Text = c.CategoryName
            });
            return View(model);
        }

        // GET: /ServiceRequests/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var viewModel = await _service.GetRequestDetailsAsync(id);
            if (viewModel == null)
            {
                return NotFound();
            }
            return View(viewModel);
        }

        // POST: /ServiceRequests/ChangeStatus
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangeStatus(int requestId, string newStatus, string? note)
        {
            var (success, message) = await _service.ChangeStatusAsync(requestId, newStatus, note);
            if (success)
            {
                TempData["SuccessMessage"] = message;
            }
            else
            {
                TempData["ErrorMessage"] = message;
            }

            return RedirectToAction(nameof(Details), new { id = requestId });
        }
    }
}
