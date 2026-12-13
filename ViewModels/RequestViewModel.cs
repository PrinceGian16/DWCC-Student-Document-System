using System.ComponentModel.DataAnnotations;
namespace DWCC_Document_System.ViewModels;
public class RequestViewModel
{
    [Required] public int DocumentTypeId { get; set; }
    [Required, StringLength(300)] public string Purpose { get; set; } = "";
    [Range(1,20)] public int NumberOfCopies { get; set; } = 1;
    public string? AdditionalRemarks { get; set; }
}
