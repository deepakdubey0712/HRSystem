using Dapper;
using Npgsql;
using HRSystem.MVC;
using HRSystem.MVC.DTO;

public class EmployeeService
{
    private readonly IConfiguration _configuration;

    public EmployeeService(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public async Task<List<EmployeeDTO>> GetEmployeesWithSalaryAsync()
    {
        using var connection = new NpgsqlConnection(_configuration.GetConnectionString("DefaultConnection"));
        var result = await connection.QueryAsync<EmployeeDTO>("SELECT * FROM GetEmployeesWithSalaryResult()");
        return result.ToList();
    }
}
