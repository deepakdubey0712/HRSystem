using Dapper;
using Npgsql;
using Microsoft.EntityFrameworkCore;

namespace HRSystem.WebAPI.Repositories
{
    public abstract class BaseRepository
    {
        private readonly IConfiguration _configuration;

        protected BaseRepository(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        protected NpgsqlConnection CreateConnection()
        {
            return new NpgsqlConnection(_configuration.GetConnectionString("DefaultConnection"));
        }
    }


    public class RoleRepository : BaseRepository, IRoleRepository
    {


        public RoleRepository(IConfiguration configuration) : base(configuration) { }


        public async Task<IEnumerable<RoleDTO>> GetAllAsync()
        {
            using var connection = CreateConnection();
            var sql = "SELECT * FROM GetAllRoles()";
            return await connection.QueryAsync<RoleDTO>(sql);

        }

        public async Task<RoleDTO?> GetByIdAsync(string id)
        {
            using var connection = CreateConnection();
            var sql = "SELECT * FROM GetRoleById(@Id)";
            return await connection.QueryFirstOrDefaultAsync<RoleDTO>(sql, new { Id = id });

        }

        public async Task CreateAsync(RoleDTO RoleDTO)
        {
            using var connection = CreateConnection();
            await connection.ExecuteAsync("CALL CreateRole(@Id, @Name, @NormalizedName, @ConcurrencyStamp)", RoleDTO);

        }

        public async Task UpdateAsync(string id, RoleDTO RoleDTO)
        {
            using var connection = CreateConnection();
            await connection.ExecuteAsync("CALL UpdateRole(@Id, @Name, @NormalizedName, @ConcurrencyStamp)",
            new { RoleDTO.Id, RoleDTO.Name, RoleDTO.NormalizedName, RoleDTO.ConcurrencyStamp });
        }

        public async Task DeleteAsync(string id)
        {
            using var connection = CreateConnection();
            await connection.ExecuteAsync("CALL DeleteRole(@Id)", new { Id = id });

        }
    }
}