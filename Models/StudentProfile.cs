using System.ComponentModel.DataAnnotations;
namespace DWCC_Document_System.Models;
public class StudentProfile
{
    public int StudentId { get; set; }
    public int UserId { get; set; }
    [Required] public string StudentNumber { get; set; } = "";
    [Required] public string Program { get; set; } = "";
    [Required] public string YearLevel { get; set; } = "";
    public AppUser? User { get; set; }
    public List<DocumentRequest> Requests { get; set; } = new();
}
