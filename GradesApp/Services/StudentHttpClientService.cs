using GradesApp.Models;

namespace GradesApp.Services
{
    public class StudentHttpClientService
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<StudentHttpClientService> _logger;

        public StudentHttpClientService(HttpClient httpClient, ILogger<StudentHttpClientService> logger)
        {
            _httpClient = httpClient;
            _logger = logger;
        }

        public async Task<List<StudentApiResponse>?> GetAllStudentsAsync()
        {
            try
            {
                return await _httpClient.GetFromJsonAsync<List<StudentApiResponse>>("api/students");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to fetch all students from Students Service.");
                return null; 
            }
        }

        public async Task<StudentApiResponse?> GetStudentByIdAsync(int id)
        {
            try
            {
                var response = await _httpClient.GetAsync($"api/students/{id}");
                if (response.IsSuccessStatusCode)
                {
                    return await response.Content.ReadFromJsonAsync<StudentApiResponse>();
                }
                return null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to fetch student with ID {StudentId} from Students Service.", id);
                return null;
            }
        }
    }
}
