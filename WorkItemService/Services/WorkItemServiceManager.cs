using WorkItemService.DTOs;
using WorkItemService.Interfaces;
using WorkItemService.Models;

namespace WorkItemService.Services
{
    public class WorkItemServiceManager : IWorkItemService
    {
        private readonly IWorkItemRepository _repository;

        public WorkItemServiceManager(IWorkItemRepository repository)
        {
            _repository = repository;
        }
        public async Task<IEnumerable<WorkItemDto>> GetAllAsync()
        {
            var items = await _repository.GetAllAsync();

            return items.Select(x => new WorkItemDto
            {
                Id = x.Id,
                Title = x.Title,
                Description = x.Description,
                DueDate = x.DueDate,
                Priority = x.Priority,
                Status = x.Status,
                AssignedUserId = x.AssignedUserId,
                CreatedAt = x.CreatedAt
            });
        }

        public async Task<WorkItemDto?> GetByIdAsync(int id)
        {
            var item = await _repository.GetByIdAsync(id);

            if (item == null)
                return null;

            return new WorkItemDto
            {
                Id = item.Id,
                Title = item.Title,
                Description = item.Description,
                DueDate = item.DueDate,
                Priority = item.Priority,
                Status = item.Status,
                AssignedUserId = item.AssignedUserId,
                CreatedAt = item.CreatedAt
            };
        }
        public async Task<WorkItemDto> CreateAsync(CreateWorkItemDto dto)
        {
            var item = new WorkItem
            {
                Title = dto.Title,
                Description = dto.Description,
                DueDate = dto.DueDate,
                Priority = dto.Priority,
                Status = "Pending",
                CreatedAt = DateTime.UtcNow
            };

            var created = await _repository.CreateAsync(item);

            return new WorkItemDto
            {
                Id = created.Id,
                Title = created.Title,
                Description = created.Description,
                DueDate = created.DueDate,
                Priority = created.Priority,
                Status = created.Status,
                AssignedUserId = created.AssignedUserId,
                CreatedAt = created.CreatedAt
            };
        }

    }
}
