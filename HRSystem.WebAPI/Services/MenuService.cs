using Dapper;
using Npgsql;
using HRSystem.WebAPI.DTOs;
using System.Data;
public class MenuService
{
    private readonly IConfiguration _configuration;

    public MenuService(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public async Task<List<MenuDto>> GetMenusByRoleIdsAsync(List<string> roleIds)
    {
        using var connection = new NpgsqlConnection(_configuration.GetConnectionString("DefaultConnection"));
        await connection.OpenAsync();

        var parameters = new DynamicParameters();
        parameters.Add("@RoleIds", roleIds.ToArray());

        var query = "SELECT * FROM get_menus_by_roles(@RoleIds)";
        var result = await connection.QueryAsync<MenuDto>(query, parameters, commandType: CommandType.Text);

        return result.ToList();
    }


}