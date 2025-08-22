namespace HRSystem.MVC.Models
{
    public class Menu
    {
        public int? MenuId { get; set; }
        public string? Label { get; set; }
        public string? ControllerName { get; set; }
        public string? ActionName { get; set; }
        public string? Icon { get; set; }

        public ICollection<RoleMenu>? RoleMenus { get; set; }
    }

    public class RoleMenu
    {
        public int RoleMenuId { get; set; }
        public string? RoleId { get; set; } // TEXT to match AspNetRoles.Id
        public int MenuId { get; set; }

        public Menu? Menu { get; set; }
    }
}
