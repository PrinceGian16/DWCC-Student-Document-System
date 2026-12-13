using System.ComponentModel.DataAnnotations;
namespace DWCC_Document_System.ViewModels;
public class LoginViewModel
{
    [Required, EmailAddress] public string Email { get; set; } = "";
    [Required, DataType(DataType.Password)] public string Password { get; set; } = "";
}
