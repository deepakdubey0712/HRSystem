using HRSystem.MVC.Models;

public class GradeApiService
{
    private readonly HttpClient _httpClient;

    public GradeApiService(IHttpClientFactory httpClientFactory)
    {
        _httpClient = httpClientFactory.CreateClient(nameof(GradeApiService));
    }


    public async Task<List<Grade>> GetAllAsync() =>
        await _httpClient.GetFromJsonAsync<List<Grade>>("GradeManagement") ?? new List<Grade>();

    public async Task<Grade?> GetByIdAsync(int id) =>
        await _httpClient.GetFromJsonAsync<Grade>($"GradeManagement/{id}");

    public async Task<bool> CreateAsync(Grade grade)
    {
        var response = await _httpClient.PostAsJsonAsync("GradeManagement", grade);
        return response.IsSuccessStatusCode;
    }

    public async Task<bool> UpdateAsync(Grade grade)
    {
        var response = await _httpClient.PutAsJsonAsync($"GradeManagement/{grade.GradeID}", grade);
        return response.IsSuccessStatusCode;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var response = await _httpClient.DeleteAsync($"GradeManagement/{id}");
        return response.IsSuccessStatusCode;
    }
}
