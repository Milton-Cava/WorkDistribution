using WorkItemService.DTOs;

namespace WorkItemService.Services
{
    public class UserApiService
    {
        //consumir api de usuario
        private readonly HttpClient _httpClient;

        public UserApiService(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient("UserService");
        }

        public async Task<List<UserDto>> GetUsersAsync()
        {
            var users = await _httpClient.GetFromJsonAsync<List<UserDto>>("api/users");

            return users ?? new List<UserDto>();
        }
    }
}
