using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using e_JIRAMA.Models;
using e_JIRAMA.Data;
using e_JIRAMA.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddScoped<ServiceEmails>();

builder.Services.AddControllersWithViews();
builder.Services.AddScoped<ServiceNotifications>();

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
{
    options.Password.RequiredLength = 6;
    options.Password.RequireDigit = false;
    options.Password.RequireUppercase = false;
    options.Password.RequireLowercase = false;
    options.Password.RequireNonAlphanumeric = false;
    options.User.RequireUniqueEmail = true;
})
.AddEntityFrameworkStores<ApplicationDbContext>()
.AddDefaultTokenProviders();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
    foreach (var role in new[] { "Client", "JIRAMA", "Admin" })
    {
        if (!await roleManager.RoleExistsAsync(role))
        {
            await roleManager.CreateAsync(new IdentityRole(role));
        }
    }

    var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
    var emailJirama = app.Configuration["AdminJirama:Email"];
    var motDePasseJirama = app.Configuration["AdminJirama:MotDePasse"];
    if (!string.IsNullOrWhiteSpace(emailJirama) && !string.IsNullOrWhiteSpace(motDePasseJirama))
    {
        var admin = await userManager.FindByEmailAsync(emailJirama);
        if (admin is null)
        {
            admin = new ApplicationUser
            {
                UserName = emailJirama,
                Email = emailJirama,
                NomComplet = "JIRAMA",
                Quartier = "Non précisé"
            };
            await userManager.CreateAsync(admin, motDePasseJirama);
        }
        if (!await userManager.IsInRoleAsync(admin, "JIRAMA"))
        {
            await userManager.AddToRoleAsync(admin, "JIRAMA");
        }
    }

    var emailAdmin = app.Configuration["Admin:Email"];
    var motDePasseAdmin = app.Configuration["Admin:MotDePasse"];
    if (!string.IsNullOrWhiteSpace(emailAdmin) && !string.IsNullOrWhiteSpace(motDePasseAdmin))
    {
        var superAdmin = await userManager.FindByEmailAsync(emailAdmin);
        if (superAdmin is null)
        {
            superAdmin = new ApplicationUser
            {
                UserName = emailAdmin,
                Email = emailAdmin,
                NomComplet = "Administrateur",
                Quartier = "Non précisé"
            };
            await userManager.CreateAsync(superAdmin, motDePasseAdmin);
        }
        if (!await userManager.IsInRoleAsync(superAdmin, "Admin"))
        {
            await userManager.AddToRoleAsync(superAdmin, "Admin");
        }
    }
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

app.UseAuthentication();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
