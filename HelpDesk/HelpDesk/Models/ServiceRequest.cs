using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HelpDesk.Models
{
    [Table("servicerequests")]
    public class ServiceRequest
    {
        [Key]
        [Column("id")]
        public int RequestId { get; set; }

        [Required]
        [StringLength(20)]
        [Column("referenceCode")]
        public string ReferenceCode { get; set; } = string.Empty;

        [Required(ErrorMessage = "Requester name is required.")]
        [StringLength(100)]
        [Column("requesterName")]
        public string RequesterName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Requester email is required.")]
        [EmailAddress(ErrorMessage = "Invalid email format.")]
        [StringLength(150)]
        [Column("requesterEmail")]
        public string RequesterEmail { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please select a category.")]
        [Column("Categories_id")]
        public int CategoryId { get; set; }

        [Required(ErrorMessage = "Title is required.")]
        [MinLength(5, ErrorMessage = "Title must be at least 5 characters long.")]
        [StringLength(200)]
        [Column("title")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Description is required.")]
        [Column("description")]
        public string Description { get; set; } = string.Empty;

        [Required]
        [StringLength(45)]
        [Column("priority")]
        public string Priority { get; set; } = "Medium"; // Low, Medium, High

        [Required]
        [StringLength(20)]
        [Column("status")]
        public string Status { get; set; } = "Open"; // Open, In Progress, Resolved, Closed

        [Column("createdAt")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        [Column("updatedAt")]
        public DateTime? UpdatedAt { get; set; }

        // Navigation properties
        [ForeignKey("CategoryId")]
        public Category? Category { get; set; }

        public ICollection<RequestStatusHistory> StatusHistory { get; set; } = new List<RequestStatusHistory>();
    }
}
