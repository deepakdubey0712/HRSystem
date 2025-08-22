using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using HRSystem.MVC.DTO;


public class MenuApiService
{
    private readonly HttpClient _httpClient;

    public MenuApiService(IHttpClientFactory httpClientFactory)
    {
        _httpClient = httpClientFactory.CreateClient(nameof(MenuApiService));
    }

    public async Task<List<MenuDTO>> GetMenusAsync(List<string> roleIds)
    {
        var response = await _httpClient.PostAsJsonAsync("menus/byroles", roleIds);

        if (!response.IsSuccessStatusCode) return new List<MenuDTO>();

        var menus = await response.Content.ReadFromJsonAsync<List<MenuDTO>>();
        return menus ?? new List<MenuDTO>();
    }

   
}