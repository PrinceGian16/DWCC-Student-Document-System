using System.ComponentModel.DataAnnotations;
namespace DWCC_Document_System.Models;
public class DocumentType
{
    public int DocumentTypeId { get; set; }
    [Required, StringLength(120)] public string DocumentName { get; set; } = "";
    public string Description { get; set; } = "";
    public bool Availability { get; set; } = true;
    public decimal Fee { get; set; } = 50m;
    public List<DocumentRequest> Requests { get; set; } = new();
}
