using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Authorization;
using Microsoft.Identity.Web;
using Microsoft.Identity.Web.UI;
using PartsUnlimitedWebsite.Data;
using PartsUnlimitedWebsite.Data.EntityFramework;
using PartsUnlimitedWebsite.Models;
using PartsUnlimitedWebsite.Repositories;
using PartsUnlimitedWebsite.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
var mvcBuilder = builder.Services.AddControllersWithViews();

// Add Razor Pages (required for Microsoft Identity Web UI)
builder.Services.AddRazorPages();

// Add Memory Cache
builder.Services.AddMemoryCache();

// Add database context
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? 
    throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

builder.Services.AddDbContext<PartsUnlimitedContext>(options =>
    options.UseSqlServer(connectionString));

builder.Services.AddScoped<IPartsUnlimitedContext, PartsUnlimitedContext>();
builder.Services.AddScoped(typeof(IRepository<>), typeof(PartsUnlimitedWebsite.Repositories.EntityFramework.Repository<>));
builder.Services.AddScoped<ShoppingCart>(sp => ShoppingCart.GetCart(
    sp.GetRequiredService<IPartsUnlimitedContext>(),
    sp.GetRequiredService<IHttpContextAccessor>().HttpContext!));
builder.Services.AddHttpContextAccessor();

// Add Search Service
builder.Services.AddScoped<IProductSearchService, ProductSearchService>();

// Add Order Services
builder.Services.AddScoped<IOrdersQuery, OrdersQuery>();
builder.Services.AddScoped<ITelemetryProvider, TelemetryProvider>();
builder.Services.AddScoped<IShippingTaxCalculator, ShippingTaxCalculator>();

// Configure Microsoft Entra ID authentication
builder.Services.AddAuthentication(OpenIdConnectDefaults.AuthenticationScheme)
    .AddMicrosoftIdentityWebApp(builder.Configuration.GetSection("AzureAd"));

// Add Microsoft Identity Web UI
mvcBuilder.AddMicrosoftIdentityUI();

// Configure authorization
builder.Services.AddAuthorization(options =>
{
    // Require authenticated users by default
    options.FallbackPolicy = new AuthorizationPolicyBuilder()
        .RequireAuthenticatedUser()
        .Build();
});

var app = builder.Build();

// Initialize the database
await PartsUnlimitedWebsite.Data.DbInitializer.Initialize(app.Services);

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// Add Microsoft Identity UI routes (for signin/signout)
app.MapRazorPages();

app.Run();