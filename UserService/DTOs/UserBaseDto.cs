using System.ComponentModel.DataAnnotations;

namespace UserService.DTOs
{
    public class UserBaseDto
    {
        [Required]
        [MaxLength(100)]
        public required string Name { get; set; }
        [Required]
        [EmailAddress]
        [MaxLength(150)]
        public required string Email { get; set; }
    }
}
