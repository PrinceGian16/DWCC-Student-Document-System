using System.ComponentModel.DataAnnotations;
namespace DWCC_Document_System.Models;
public class DocumentRequest
{
    [Key]
    public int RequestId { get; set; }
    public int StudentId { get; set; }
    public int DocumentTypeId { get; set; }
    public DateTime DateRequested { get; set; } = DateTime.Now;
    [Required, StringLength(300)] public string Purpose { get; set; } = "";
    [Range(1, 20)] public int NumberOfCopies { get; set; } = 1;
    public decimal TotalAmount { get; set; }
    public string Status { get; set; } = "Pending";
    public string? Remarks { get; set; }
    public string PaymentMethod { get; set; } = "Manual Payment";
    public string PaymentStatus { get; set; } = "Unpaid";
    public StudentProfile? Student { get; set; }
    public DocumentType? DocumentType { get; set; }
    public List<StatusHistory> History { get; set; } = new();
    public ReleaseRecord? ReleaseRecord { get; set; }
}
