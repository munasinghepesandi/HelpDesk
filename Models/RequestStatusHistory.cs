using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HelpDesk.Models
{
    [Table("requeststatushistory")]
    public class RequestStatusHistory
    {
        [Key]
        [Column("id")]
        public int HistoryId { get; set; }

        [Required]
        [Column("ServiceRequests_id")]
        public int RequestId { get; set; }

        [StringLength(20)]
        [Column("previousStatus")]
        public string? PreviousStatus { get; set; }

        [Required]
        [StringLength(20)]
        [Column("newStatus")]
        public string NewStatus { get; set; } = string.Empty;

        [Column("note")]
        public string? Note { get; set; }

        [Column("changedAt")]
        public DateTime ChangedAt { get; set; } = DateTime.Now;

        // Navigation property
        [ForeignKey("RequestId")]
        public ServiceRequest? ServiceRequest { get; set; }
    }
}
