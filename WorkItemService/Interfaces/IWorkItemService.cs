using WorkItemService.DTOs;

namespace WorkItemService.Interfaces
{
    public interface IWorkItemService
    {
        Task<IEnumerable<WorkItemDto>> GetAllAsync();

        Task<WorkItemDto?> GetByIdAsync(int id);

        Task<WorkItemDto> CreateAsync(CreateWorkItemDto dto);
    }
}
