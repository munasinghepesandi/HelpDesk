using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace HelpDesk.Models.ViewModels
{
    public class CreateServiceRequestViewModel
    {
        [Required(ErrorMessage = "Requester name is required.")]
        [StringLength(100)]
        public string RequesterName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Requester email is required.")]
        [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
        [StringLength(150)]
        public string RequesterEmail { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please select a category.")]
        public int CategoryId { get; set; }

        [Required(ErrorMessage = "Title is required.")]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Description is required.")]
        public string Description { get; set; } = string.Empty;

        [Required]
        public string Priority { get; set; } = "Medium";

        public IEnumerable<SelectListItem>? Categories { get; set; }
    }
}
