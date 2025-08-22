using HRSystem.MVC.Models;

public class SalaryComponentApiService
{
    private readonly HttpClient _httpClient;
    public SalaryComponentApiService(IHttpClientFactory httpClientFactory)
    {
        _httpClient = httpClientFactory.CreateClient(nameof(SalaryComponentApiService));
    }

    public async Task<List<SalaryComponent>> GetAllAsync() =>
        await _httpClient.GetFromJsonAsync<List<SalaryComponent>>("SalaryComponent") ?? new List<SalaryComponent>();

    public async Task<SalaryComponent?> GetByIdAsync(int id) =>
        await _httpClient.GetFromJsonAsync<SalaryComponent>($"SalaryComponent/{id}");

    public async Task<bool> CreateAsync(SalaryComponent salaryComponent)
    {
        var response = await _httpClient.PostAsJsonAsync("SalaryComponent", salaryComponent);
        return response.IsSuccessStatusCode;
    }

    public async Task<bool> UpdateAsync(SalaryComponent salaryComponent)
    {
        var response = await _httpClient.PutAsJsonAsync($"SalaryComponent/{salaryComponent.ComponentID}", salaryComponent);
        return response.IsSuccessStatusCode;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var response = await _httpClient.DeleteAsync($"SalaryComponent/{id}");
        return response.IsSuccessStatusCode;
    }
}
