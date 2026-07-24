using System.ComponentModel.DataAnnotations;

namespace WorkItemService.DTOs
{
    public class WorkItemBase
    {
        [Required]
        [MaxLength(150)]
        public required string Title { get; set; }
        public string ? Description { get; set; }
        [Required]
        public DateTime DueDate { get; set; }
        public string Priority { get; set; } = "low";
    }
}
