namespace WorkItemService.Models
{
    public class WorkItem
    {
        public int Id { get; set; }
        public required string Title { get; set; }
        public string? Description { get; set; }

        public DateTime DueDate { get; set; }

        public string Priority { get; set; } = "low";

        public string Status { get; set; } = "Pending";

        public string? AssignedUser { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    }
}
