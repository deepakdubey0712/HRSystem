using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/menus")]
public class MenusController : ControllerBase
{
    private readonly MenuService _menuService;

    public MenusController(MenuService menuService)
    {
        _menuService = menuService;
    }

    [HttpPost("byroles")]
    public async Task<IActionResult> GetMenusByRoles([FromBody] List<string> roleIds)
    {
        var menus = await _menuService.GetMenusByRoleIdsAsync(roleIds);
        return Ok(menus);
    }
}