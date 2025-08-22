using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.AspNetCore.Http;

public class UserRoleService
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public UserRoleService(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public List<string> GetUserRolesFromToken()
    {
        var token = _httpContextAccessor.HttpContext?.Session.GetString("JWToken");
        var roles = new List<string>();

        if (!string.IsNullOrEmpty(token))
        {
            var handler = new JwtSecurityTokenHandler();
            var jwt = handler.ReadJwtToken(token);
            roles = jwt.Claims
                .Where(c => c.Type == ClaimTypes.Role)
                .Select(c => c.Value)
                .ToList();
        }

        return roles;
    }
}
