using System.ComponentModel.DataAnnotations;

namespace HelpDesk.Models.ViewModels
{
    public class ServiceRequestDetailsViewModel
    {
        public ServiceRequest Request { get; set; } = null!;
        public List<RequestStatusHistory> History { get; set; } = new();

        [Required(ErrorMessage = "Please select a new status.")]
        public string NewStatus { get; set; } = string.Empty;

        public string? Note { get; set; }
        public List<string> AllowedNextStatuses { get; set; } = new();
    }
}
