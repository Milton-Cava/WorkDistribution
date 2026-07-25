using Microsoft.EntityFrameworkCore;
using WorkItemService.Data;
using WorkItemService.Interfaces;
using WorkItemService.Models;

namespace WorkItemService.Repositories
{
    public class WorkItemRepository : IWorkItemRepository
    {
        private readonly ApplicationDbContext _context;

        public WorkItemRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<WorkItem>> GetAllAsync()
        {
            return await _context.WorkItems.ToListAsync();
        }
        public async Task<WorkItem?> GetByIdAsync(int id)
        {
            return await _context.WorkItems.FirstOrDefaultAsync(w => w.Id == id);
        }

        public async Task<WorkItem> CreateAsync(WorkItem workItem)
        {
           await  _context.WorkItems.AddAsync(workItem);
            await _context.SaveChangesAsync();
            return workItem;
        }

        public async Task UpdateAsync(WorkItem workItem)
        {
            _context.WorkItems.Update(workItem);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<WorkItem>> GetPendingAsync()
        {
            return  await _context.WorkItems
                .Where(w => w.Status == "Pending")
                .ToListAsync();
        }

        public async Task<IEnumerable<WorkItem>> GetAssignedToUserAsync(int userId)
        {
            return await _context.WorkItems
                .Where(w =>w.AssignedUserId == userId)
                .ToListAsync();
        }
    }
}
