using System.ComponentModel.DataAnnotations;

namespace DWCC_Document_System.Models;
public class StatusHistory
{
    [Key]
    public int HistoryId { get; set; } 
    public int RequestId { get; set; }
    public int UpdatedBy { get; set; }
    public string Status { get; set; } = "";
    public string? Remarks { get; set; }
    public DateTime DateUpdated { get; set; } = DateTime.Now;
    public DocumentRequest? Request { get; set; }
    public AppUser? UpdatedByUser { get; set; }
}
