using System.Text;
using Newtonsoft.Json;

public class RoleApiService
{
    private readonly HttpClient _httpClient;

    public RoleApiService(IHttpClientFactory httpClientFactory)
    {
        _httpClient = httpClientFactory.CreateClient(nameof(RoleApiService));
    }


    public async Task<List<RoleDTO>> GetAllAsync() =>
        await _httpClient.GetFromJsonAsync<List<RoleDTO>>("roles") ?? new List<RoleDTO>();

    public async Task<RoleDTO?> GetByIdAsync(string id) =>
        await _httpClient.GetFromJsonAsync<RoleDTO>($"roles/{id}");

    public async Task<bool> CreateAsync(RoleDTO roleDTO)
    {
        var response = await _httpClient.PostAsJsonAsync("roles", roleDTO);
        return response.IsSuccessStatusCode;
    }

    public async Task<bool> UpdateAsync(RoleDTO roleDTO)
    {
        var response = await _httpClient.PutAsJsonAsync($"roles/{roleDTO.Id}", roleDTO);
        return response.IsSuccessStatusCode;
    }

    public async Task<bool> DeleteAsync(string id)
    {
        var response = await _httpClient.DeleteAsync($"roles/{id}");
        return response.IsSuccessStatusCode;
    }
     
}
