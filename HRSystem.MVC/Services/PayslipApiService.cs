using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using HRSystem.MVC.DTO;
public class PayslipApiService
{
    private readonly HttpClient _httpClient;

    public PayslipApiService(IHttpClientFactory httpClientFactory)
    {
        _httpClient = httpClientFactory.CreateClient(nameof(PayslipApiService));
    }
    public async Task<PayslipResponseDTO?> GeneratePayslipAsync(PayslipDTO dto)
    {

        var response = await _httpClient.PostAsJsonAsync("Payslip/generate", dto);

        if (response.IsSuccessStatusCode)
        {
            var json = await response.Content.ReadAsStringAsync();
            Console.WriteLine("Raw JSON from API: " + json);

            // Parse the wrapper and extract the 'payslip' object
            var wrapper = JObject.Parse(json);
            var payslipJson = wrapper["payslip"]?.ToString();

            if (!string.IsNullOrEmpty(payslipJson))
            {

                var payslipresponse = JsonConvert.DeserializeObject<PayslipResponseDTO>(payslipJson);
                return payslipresponse;

            }
        }

        return null;

    }








    // public async Task<Payslip?> GetPayslipAsync(int employeeId, int month, int year)
    // {
    //     return await _httpClient.GetFromJsonAsync<Payslip>($"PayslipManagement/{employeeId}/{month}/{year}");
    // }
    // public async Task<IEnumerable<Payslip?>> GetAllPayslipsAsync()
    // {
    //     return await _httpClient.GetFromJsonAsync<IEnumerable<Payslip?>>("PayslipManagement") ?? new List<Payslip>();
    // }
}