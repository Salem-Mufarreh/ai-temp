using foras_core_application.Services.Interfaces.Infrastructure;

namespace foras_core_infrastructure;

public class ForasService(HttpClient client) : IForasService
{
    public async Task<string> GetJobDescription(Guid id)
    {
        var response = await client.GetAsync($"api/v1/opportunities/{id}");
        
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadAsStringAsync();
    }
}