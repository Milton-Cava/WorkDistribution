using WorkItemService.Models;

namespace WorkItemService.Interfaces
{
    public interface IWorkItemRepository
    {
        Task<IEnumerable<WorkItem>> GetAllAsync();
        Task<WorkItem?> GetByIdAsync(int id);
        Task<WorkItem> CreateAsync(WorkItem workItem);
        Task UpdateAsync(WorkItem workItem);

        //consultamos que tareas estan pendientes y cuales estan asignadas a un usuario
        Task<IEnumerable<WorkItem>> GetPendingAsync();
        Task<IEnumerable<WorkItem>> GetAssignedToUserAsync(int userId);
    }
}
