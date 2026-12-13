using System.ComponentModel.DataAnnotations;

namespace DWCC_Document_System.Models
{
    public class AppUser
    {
        [Key]
        public int UserId { get; set; }

        [Required]
        [StringLength(120)]
        public string FullName { get; set; } = "";

        [Required]
        [EmailAddress]
        [StringLength(150)]
        public string Email { get; set; } = "";

        [Required]
        public string PasswordHash { get; set; } = "";

        [Required]
        public string Role { get; set; } = "Student";

        public string AccountStatus { get; set; } = "Active";

        public StudentProfile? Student { get; set; }
    }
}
