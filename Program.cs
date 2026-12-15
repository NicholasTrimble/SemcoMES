using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Authorization;
using Microsoft.EntityFrameworkCore;
using SemcoMes.Data;
using SemcoMes.Hubs;
using SemcoMes.Security;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite(connectionString));

builder.Services.AddDefaultIdentity<IdentityUser>(options =>
{
    options.SignIn.RequireConfirmedAccount = false;
    options.User.RequireUniqueEmail = true;
})
.AddEntityFrameworkStores<ApplicationDbContext>()
.AddUserValidator<FlaktgroupEmailValidator>(); // Enforce @flaktgroup.com emails


builder.Services.AddScoped<SemcoMes.Services.EpicorSyncService>();
builder.Services.AddMemoryCache();
builder.Services.AddHostedService<SemcoMes.Services.ActiveCycleBackgroundService>();
builder.Services.AddScoped<SemcoMes.Services.SafetySyncService>();
builder.Services.AddSingleton<SemcoMes.Services.SafetyEmailBackgroundService>();
builder.Services.AddHostedService(sp => sp.GetRequiredService<SemcoMes.Services.SafetyEmailBackgroundService>());



builder.Services.AddHttpClient();
builder.Services.AddSignalR();

// Require login globally across all controllers unless [AllowAnonymous] is specified
builder.Services.AddControllersWithViews(options =>
{
    var policy = new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build();
    options.Filters.Add(new AuthorizeFilter(policy));
});

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}


// Auto-create database & seed default @flaktgroup.com account on startup
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var context = services.GetRequiredService<ApplicationDbContext>();
    context.Database.Migrate(); // Uses EF Migrations instead of EnsureCreated()

    var userManager = services.GetRequiredService<UserManager<IdentityUser>>();
    var adminEmail = "nicholas.trimble@flaktgroup.com";

    if (await userManager.FindByEmailAsync(adminEmail) == null)
    {
        var adminUser = new IdentityUser
        {
            UserName = adminEmail,
            Email = adminEmail,
            EmailConfirmed = true
        };
        // Meets default Identity password requirements (upper, lower, number, symbol)
        await userManager.CreateAsync(adminUser, "Semco2026!");
    }
}





app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");
app.MapRazorPages();
app.MapHub<ShopFloorHub>("/hubs/shopfloor");

app.Run();