using HRSystem.MVC.DTO;
using HRSystem.MVC.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Text;
using System.Net.Http.Headers;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication;

[AllowAnonymous]
public class AuthController : Controller
{
    private readonly IHttpClientFactory _httpClientFactory;

    public AuthController(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }

    [HttpGet]
    public IActionResult Register()
    {
        if (User.Identity?.IsAuthenticated == true)
            return RedirectToAction("Index", "Dashboard");

        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Register(Register model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var client = _httpClientFactory.CreateClient("AuthAPI");
        var jsonPayload = JsonConvert.SerializeObject(model);
        var content = new StringContent(jsonPayload, Encoding.UTF8, "application/json");

        var response = await client.PostAsync("auth/register", content);

        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content.ReadAsStringAsync();
            ModelState.AddModelError("", $"Registration failed: {error}");
            return View(model);
        }

        return RedirectToAction("Login", "Auth");
    }

    [HttpGet]
    public IActionResult Login()
    {
        if (User.Identity?.IsAuthenticated == true)
            return RedirectToAction("Index", "Dashboard");

        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Login(Login model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var client = _httpClientFactory.CreateClient("AuthAPI");
        var jsonPayload = JsonConvert.SerializeObject(model);
        var content = new StringContent(jsonPayload, Encoding.UTF8, "application/json");

        var response = await client.PostAsync("auth/login", content);

        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content.ReadAsStringAsync();
            ModelState.AddModelError("", $"Invalid login attempt: {error}");
            return View(model);
        }

        var json = await response.Content.ReadAsStringAsync();
        var loginResponse = JObject.Parse(json);

        var token = loginResponse["token"]?.ToString();
        var menusJson = loginResponse["menus"]?.ToString();

        var menus = !string.IsNullOrEmpty(menusJson) ? JsonConvert.DeserializeObject<List<MenuDTO>>(menusJson) : new List<MenuDTO>();

        // Store token and menus in session
        HttpContext.Session.SetString("AuthToken", token ?? "");
        HttpContext.Session.SetString("Menus", JsonConvert.SerializeObject(menus));

        // Optional: Set Authorization header for future API calls
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        // Step 2: Sign in using Cookie Authentication
        var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, loginResponse["username"]?.ToString() ?? "User"),
                new Claim(ClaimTypes.NameIdentifier, loginResponse["userId"]?.ToString() ?? "0"),
                // Add other claims if needed
            };

        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        var principal = new ClaimsPrincipal(identity);

        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);

        // Redirect to dashboard
        return RedirectToAction("Index", "Dashboard");

    }

    [HttpPost]
    public IActionResult Logout()
    {
        HttpContext.Session.Clear();
        Response.Cookies.Delete(".AspNetCore.Cookies");

        return RedirectToAction("Login", "Auth");
    }
}
