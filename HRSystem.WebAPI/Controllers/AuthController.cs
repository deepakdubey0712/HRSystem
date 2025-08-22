using HRSystem.WebAPI.Models; // Import your Register and Login models
using HRSystem.WebAPI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity; // For IdentityUser and role management
using Microsoft.AspNetCore.Mvc; // For API controller and routing
using Microsoft.IdentityModel.Tokens; // For JWT token creation
using System.IdentityModel.Tokens.Jwt; // For handling JWT tokens
using System.Security.Claims; // For adding claims to the token
using System.Text;
using System.Text.Json; // For encoding the secret key

namespace HRSystem.WebAPI.Controllers
{
    [AllowAnonymous]
    [ApiController] // Marks this class as an API controller
    [Route("api/[controller]")] // Route will be: api/auth
    public class AuthController : ControllerBase
    {
        // Injected services for user and role management, and configuration
        //private readonly UserManager<IdentityUser> _userManager;
        private readonly UserManager<ApplicationUser> _userManager;

        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly IConfiguration _configuration;

        private readonly JwtTokenService _jwtTokenService;

        // Constructor to receive dependencies via Dependency Injection
        public AuthController(UserManager<ApplicationUser> userManager,
                       RoleManager<IdentityRole> roleManager,
                       IConfiguration configuration,
                       JwtTokenService jwtTokenService)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _configuration = configuration;
            _jwtTokenService = jwtTokenService;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] Login model)
        {
            if (string.IsNullOrWhiteSpace(model.Username) || string.IsNullOrWhiteSpace(model.Password))
                return BadRequest("Username and password are required.");

            var user = await _userManager.FindByNameAsync(model.Username);
            if (user == null || !await _userManager.CheckPasswordAsync(user, model.Password))
                return Unauthorized("Invalid username or password.");

            // Get role names
            var roleNames = await _userManager.GetRolesAsync(user);

            // Get role IDs from RoleManager
            var roleIds = _roleManager.Roles
                .Where(r => r.Name != null && (roleNames ?? new List<string>()).Contains(r.Name))
                .Select(r => r.Id)
                .ToList();

            // Generate JWT token with role IDs
            var token = _jwtTokenService.GenerateToken(user, roleIds);

            // ✅ Step 1: Fetch menus using MenuService
            var menuClient = HttpContext.RequestServices.GetRequiredService<MenuService>();
            var menus = await menuClient.GetMenusByRoleIdsAsync(roleIds);

            // ✅ Step 2: Store menus in Session (TempData is not available in API controllers)
            HttpContext.Session.SetString("Menus", JsonSerializer.Serialize(menus));

            return Ok(new
            {
                token,
                username = user.UserName,
                roleIds,
                menus
            });

        }



        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] Register model)
        {
            // Validate username
            if (string.IsNullOrWhiteSpace(model.Username))
                return BadRequest("Username is required.");

            // Validate password
            if (string.IsNullOrWhiteSpace(model.Password))
                return BadRequest("Password is required.");

            // Validate role
            if (string.IsNullOrWhiteSpace(model.Role))
                return BadRequest("Role is required.");

            // Create a new user
            var user = new ApplicationUser
            {
                UserName = model.Username,
                Email = model.Email
            };

            var result = await _userManager.CreateAsync(user, model.Password);

            // If user creation failed, return errors
            if (!result.Succeeded)
                return BadRequest(result.Errors);

            // Check if the role exists, if not, create it
            var roleExists = await _roleManager.RoleExistsAsync(model.Role);
            if (!roleExists)
            {
                var roleResult = await _roleManager.CreateAsync(new IdentityRole(model.Role));
                if (!roleResult.Succeeded)
                    return BadRequest(roleResult.Errors);
            }

            // Assign the user to the specified role
            var assignResult = await _userManager.AddToRoleAsync(user, model.Role);
            if (!assignResult.Succeeded)
                return BadRequest(assignResult.Errors);

            // Return success
            return Ok(new { message = "User registered successfully." });
        }



        [HttpGet("roles")]
        public IActionResult GetRoles()
        {
            var roles = _roleManager.Roles.Select(r => r.Name).ToList();
            return Ok(roles);
        }

    }
}
