using System.ComponentModel.DataAnnotations;

namespace DTO
{
    public class UserDTO
    {
        [Required]
        [StringLength(9, MinimumLength = 9)]
        public string UserId { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string LastName { get; set; } = string.Empty;

        [Range(1, 20)]
        public int ClassNumber { get; set; }

        [Required]
        [RegularExpression("Teacher|Student")]
        public string UserType { get; set; } = "Student";
    }
}