using System.Text;
using HRSystem.MVC.Models;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc.Authorization;
using Microsoft.IdentityModel.Tokens;
using HRSystem.MVC.Helpers;

using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authentication.Cookies;



// Create builder
var builder = WebApplication.CreateBuilder(args);


// // Register DbContext
// builder.Services.AddDbContext<AppDbContext>(options =>
//     options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));


// // Register Identity
// builder.Services.AddIdentity<ApplicationUser, IdentityRole>()
//     .AddEntityFrameworkStores<AppDbContext>()
//     .AddDefaultTokenProviders();



// Load JWT settings
var jwtSettings = builder.Configuration.GetSection("Jwt");
var key = jwtSettings["Key"];
var issuer = jwtSettings["Issuer"];
var audience = jwtSettings["Audience"];

if (string.IsNullOrWhiteSpace(key))
    throw new InvalidOperationException("JWT Key is missing or empty in appsettings.json.");

// Base URI for WebAPI
var apiBaseUri = new Uri("https://localhost:5001/api/");

// Add session and context access
// Add services
builder.Services.AddControllersWithViews();
builder.Services.AddHttpContextAccessor();
builder.Services.AddDistributedMemoryCache();


// Add JWT handler
builder.Services.AddTransient<JwtAuthorizationHandler>();

builder.Services.AddHttpClient("AuthAPI", client =>
{
    client.BaseAddress = apiBaseUri;
}).AddHttpMessageHandler<JwtAuthorizationHandler>();

// Register API services with JWT handler
var apiServices = new[]
{
    typeof(EmployeeApiService),
    typeof(DepartmentApiService),
    typeof(EmployeeAssignmentApiService),
    typeof(EmployeeGradeApiService),
    typeof(GradeApiService),
    typeof(SalaryComponentApiService),
    typeof(PayslipApiService),
    typeof(RoleApiService),
    typeof(MenuApiService)
};

foreach (var serviceType in apiServices)
{
    builder.Services.AddHttpClient(serviceType.Name, client =>
    {
        client.BaseAddress = apiBaseUri;
    }).AddHttpMessageHandler<JwtAuthorizationHandler>();

    builder.Services.AddTransient(serviceType);
}

// // MVC with global [Authorize]
builder.Services.AddControllersWithViews(options =>
{
    options.Filters.Add(new AuthorizeFilter());
});

// Authentication
// builder.Services.AddAuthentication(options =>
// {
//     options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
//     options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
// }).AddJwtBearer(options =>
// {
//     options.TokenValidationParameters = new TokenValidationParameters
//     {
//         ValidateIssuer = true,
//         ValidateAudience = true,
//         ValidateLifetime = true,
//         ValidateIssuerSigningKey = true,
//         ValidIssuer = issuer,
//         ValidAudience = audience,
//         IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key))
//     };
// });

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = CookieAuthenticationDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = CookieAuthenticationDefaults.AuthenticationScheme;
}).AddCookie(options =>
{
    options.LoginPath = "/Auth/Login";
    options.LogoutPath = "/Auth/Logout";
});


builder.Services.AddAuthorization();// very imp

builder.Services.AddSingleton<IHttpContextAccessor, HttpContextAccessor>();


// Scoped services
builder.Services.AddScoped<PdfGenerator>();
builder.Services.AddScoped<UserRoleService>();
builder.Services.AddScoped<EmployeeService>();


builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});


// Build app
var app = builder.Build();

// Middleware pipeline
if (app.Environment.IsDevelopment())
{
    app.UseExceptionHandler(new ExceptionHandlerOptions
    {
        ExceptionHandlingPath = "/Home/Error",
        AllowStatusCode404Response = true
    });
  
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

app.UseSession();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Auth}/{action=Login}/{id?}");
app.Run();

