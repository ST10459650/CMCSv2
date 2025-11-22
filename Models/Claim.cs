using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.ObjectModel;
using CMCSv2.Models;

namespace CMCSv2.Models
{
    public enum ClaimStatus { Pending, Verified, Approved, Rejected }

    public class Claim
    {
        public int ClaimId { get; set; }
        public string Title { get; set; } = string.Empty;

        public int Id { get; set; }
        public int LecturerId { get; set; }
        public User? Lecturer { get; set; }
        public string LecturerName { get; set; } = string.Empty;
        public decimal HoursWorked { get; set; }
        public decimal HourlyRate { get; set; }
        public decimal Amount { get; set; }
        public string Description { get; set; } = string.Empty;
        public string Notes { get; set; } = string.Empty;
        public DateTime DateSubmitted { get; set; } = DateTime.UtcNow;
        public ClaimStatus Status { get; set; } = ClaimStatus.Pending;
        public string SupportingDocumentName { get; set; } = string.Empty;

        public int? VerifiedByUserId { get; set; }
        public User? VerifiedByUser { get; set; }
        public DateTime? VerifiedAt { get; set; }

        public int? ApprovedByUserId { get; set; }
        public User? ApprovedByUser { get; set; }
        public DateTime? ApprovedAt { get; set; }

        public ICollection<Document> Documents { get; set; } = new List<Document>();
    }
}
