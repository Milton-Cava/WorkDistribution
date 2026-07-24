using WorkItemService.Models;

namespace WorkItemService.Interfaces
{
    public interface IWorkItemRepository
    {
        Task<IEnumerable<WorkItem>> GetAllAsync();
        Task<WorkItem?> GetByIdAsync(int id);
        Task<WorkItem> CreateAsync(WorkItem workItem);
        Task UpdateAsync(WorkItem workItem);
    }
}
