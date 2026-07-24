using Microsoft.AspNetCore.Mvc;
using WorkItemService.DTOs;
using WorkItemService.Interfaces;

namespace WorkItemService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class WorkItemsController : ControllerBase
    {
        private readonly IWorkItemService _workItemService;

        public WorkItemsController(IWorkItemService workItemService)
        {
            _workItemService = workItemService;
        }
        // GET: api/workitems
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var items = await _workItemService.GetAllAsync();

            return Ok(items);
        }
        // GET: api/workitems/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var item = await _workItemService.GetByIdAsync(id);

            if (item == null)
                return NotFound();

            return Ok(item);
        }
        // POST: api/workitems
        [HttpPost]
        public async Task<IActionResult> Create(CreateWorkItemDto dto)
        {
            var created = await _workItemService.CreateAsync(dto);

            return CreatedAtAction(
                nameof(GetById),
                new { id = created.Id },
                created
            );
        }
    }
}
