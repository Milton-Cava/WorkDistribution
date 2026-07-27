using WorkItemService.DTOs;
using WorkItemService.Interfaces;
using WorkItemService.Models;

namespace WorkItemService.Services
{
    public class AssignmentService : IAssignmentService
    {
        private readonly IWorkItemRepository _workItemRepository;
        private readonly UserApiService _userApiService;

        public AssignmentService(
            IWorkItemRepository workItemRepository,
            UserApiService userApiService
            )
        {
            _workItemRepository = workItemRepository;
            _userApiService = userApiService;
        }
        //Servicio encargado de asignar automáticmente los workItems
        // segun las reglas de negocio definidas
        public async Task AssignPendingWorkItemsAsync()
        {
            //obtiene los usuarios activos
            var users = await GetAvailableUsersAsync();
            //Mientras existan WorkItems pendientes, se obtiene nuevamente 
            // la lista  ordenada para mantener la prioridad después de cada asignación.
            while (true)
            {
                //obtiene nuevamente los workItems pendientes ordenados
                var pendingItems = await GetPendingItemsAsync();
                // si ya no existen pendientes, finaliza
                if (!pendingItems.Any())
                    break;

                //siempre toma el primer WorkItem de la lista ordenada
                var nextItem = pendingItems.First();

                var bestUser = await GetBestUserAsync(users);

                if (bestUser == null)
                    break;

                nextItem.AssignedUserId = bestUser.Id;
                nextItem.Status = "Assigned";

                await _workItemRepository.UpdateAsync(nextItem);

            }
           

        }

        //Obtiene unicamente los usuarios activos desde el Userservice
        private async Task<List<UserDto>> GetAvailableUsersAsync()
        {
            var users = await _userApiService.GetUsersAsync();
            return users
                .Where(u => u.IsActive)
                .ToList();

        }

        //Obtiene los workItems pendientes y los ordena
        //por prioridad y fecha de vencimiento
        private async Task<List<WorkItem>> GetPendingItemsAsync()
        {
            var items = await _workItemRepository.GetPendingAsync();

            return items
                .OrderByDescending(x => IsNearDueDate(x))
                .ThenByDescending(x => GetPriorityValue(x.Priority))
                .ThenBy(x => x.DueDate)
                .ToList();
        }
        //Convierte la prioridad en un valor numérico
        //para facilitar el ordenamiento de los workItems
        private int GetPriorityValue(string priority)
        {
            return priority.ToLower() switch
            {
                "high" => 3,
                "medium" => 2,
                "low" => 1,
                _ => 0
            };
        }
        //
        private bool IsNearDueDate(WorkItem item)
        {
            var daysRemaining = (item.DueDate - DateTime.UtcNow).TotalDays;
            return daysRemaining <= 3 && daysRemaining >= 0; 
        }
        // varifica si el suuario esta saturado
        // Un usuario con mas de tres workItems de prioridad High
        // no puede recibir nuevas asignaciones
        private async Task <bool> IsUserSaturatedAsync(UserDto user)
        {
            var workItems = await _workItemRepository.GetAssignedToUserAsync(user.Id);

            var highPriorityCount = workItems.Count(
                w => w.Priority.Equals("high", StringComparison.OrdinalIgnoreCase));

            return highPriorityCount > 3;
        }
        //Calcula la carga de trabajo del usuario
        //contando unicmanete los workItems pendientes.
        private async Task<int> GetUserWorkloadAsync(UserDto user)
        {
            //obtiene todos los workItems del usuario
            var workItems = await _workItemRepository.GetAssignedToUserAsync(user.Id);

            return workItems.Count(w => w.Status.Equals("Pending", StringComparison.OrdinalIgnoreCase)
            ||
            w.Status.Equals("Assigned", StringComparison.OrdinalIgnoreCase)
            );
        }
        //selecciona el suario con menor carga de trabajo
        // descratando aquellos que se encuentran saturados

        private async Task<UserDto?> GetBestUserAsync(List<UserDto> users)
        {
            UserDto? selectedUser = null;
            var minWorkload = int.MaxValue;

            foreach (var user in users)
            {
                //si el usuario está saturado, se omite
                if (await IsUserSaturatedAsync(user))
                    continue;

                var workload = await GetUserWorkloadAsync(user);

                if(workload < minWorkload)
                {
                    minWorkload = workload;
                    selectedUser = user;
                }
            }
            return selectedUser;
        }
        //
    }
}
