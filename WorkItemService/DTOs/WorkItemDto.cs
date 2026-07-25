namespace WorkItemService.DTOs
{
    public class WorkItemDto:WorkItemBase
    {
        public int Id { get; set; }
        public string Status { get; set; } = "Pending";
        public int? AssignedUserId { get; set; }
        public DateTime CreatedAt { get; set; } 
    }
}
