namespace HRSystem.MVC.Models
{
    public class TokenResponse
    {
        public string? Token { get; set; }
        public DateTime Expiration { get; set; }
        public List<string>? Roles { get; set; }
        public string? Username { get; set; }
    }
}