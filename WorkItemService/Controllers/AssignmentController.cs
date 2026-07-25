using Microsoft.AspNetCore.Mvc;
using WorkItemService.Interfaces;

namespace WorkItemService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AssignmentController : ControllerBase
    {
        private readonly IAssignmentService _assignmentService;
        public AssignmentController(
            IAssignmentService assignmentService
            )
        {
            _assignmentService = assignmentService;
        }

        [HttpPost]
        public async Task<IActionResult> Assign()
        {
            await _assignmentService.AssignPendingWorkItemsAsync();
            return Ok(new
            {
                message = "WorkItems asignados correctamente"
            });
        }

    }
}
