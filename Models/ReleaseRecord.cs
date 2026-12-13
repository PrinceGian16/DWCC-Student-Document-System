using System.ComponentModel.DataAnnotations;

namespace DWCC_Document_System.Models;
public class ReleaseRecord
{
    [Key]
    public int ReleaseId { get; set; }
    public int RequestId { get; set; }
    public int ReleasedBy { get; set; }
    public DateTime DateReleased { get; set; } = DateTime.Now;
    public string ClaimReference { get; set; } = "";
    public DocumentRequest? Request { get; set; }
    public AppUser? ReleasedByUser { get; set; }
}
