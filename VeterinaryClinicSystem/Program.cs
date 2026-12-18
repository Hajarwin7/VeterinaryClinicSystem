
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using VeterinaryClinicSystem.Data;
using VeterinaryClinicSystem.Services.Implementations;
using VeterinaryClinicSystem.Services.Interfaces;
using ModelContextProtocol.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Database
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string not found.");

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));

builder.Services.AddDatabaseDeveloperPageExceptionFilter();

// Identity and Roles

builder.Services.AddDefaultIdentity<ApplicationUser>(options =>
{
    options.SignIn.RequireConfirmedAccount = false;
})
.AddRoles<IdentityRole>()
.AddEntityFrameworkStores<ApplicationDbContext>();


// MVC
builder.Services.AddControllersWithViews();

// Register application services
builder.Services.AddScoped<IAppointmentService, AppointmentService>();
builder.Services.AddScoped<IServiceCatalogService, ServiceCatalogService>();
builder.Services.AddScoped<ISpecialtyCatalogService, SpecialtyCatalogService>();
builder.Services.AddScoped<IVeterinarianManagementService, VeterinarianManagementService>();
builder.Services.AddScoped<IVeterinarianAvailabilityService, VeterinarianAvailabilityService>();
builder.Services.AddScoped<IClinicWorkingHoursService, ClinicWorkingHoursService>();
builder.Services.AddScoped<IPetManagementService, PetManagementService>();
builder.Services.AddScoped<IVaccinationRecordService, VaccinationRecordService>();

builder.Services.AddMcpServer()
    .WithHttpTransport()
    .AddAuthorizationFilters()
    .WithToolsFromAssembly();

var app = builder.Build();




using (var scope = app.Services.CreateScope())
{
    var roleManager = scope.ServiceProvider
        .GetRequiredService<RoleManager<IdentityRole>>();

    string[] roles = { "Admin", "Veterinarian", "Member" };

    foreach (var role in roles)
    {
        if (!await roleManager.RoleExistsAsync(role))
        {
            var result = await roleManager.CreateAsync(new IdentityRole(role));

            if (!result.Succeeded)
            {
                var errors = string.Join("; ",
                    result.Errors.Select(e => e.Description));

                throw new InvalidOperationException(
                    $"Failed to create role '{role}': {errors}");
            }
        }
    }

    // Bootstrap the first Admin account (Development only)
    if (app.Environment.IsDevelopment())
    {
        var userManager = scope.ServiceProvider
            .GetRequiredService<UserManager<ApplicationUser>>();

        var adminEmail = builder.Configuration["BootstrapAdmin:Email"];

        if (!string.IsNullOrWhiteSpace(adminEmail))
        {
            var adminUser = await userManager.FindByEmailAsync(adminEmail);

            if (adminUser == null)
            {
                throw new InvalidOperationException(
                    $"Bootstrap Admin user '{adminEmail}' was not found.");
            }

            if (!await userManager.IsInRoleAsync(adminUser, "Admin"))
            {
                var result = await userManager.AddToRoleAsync(adminUser, "Admin");

                if (!result.Succeeded)
                {
                    var errors = string.Join("; ",
                        result.Errors.Select(e => e.Description));

                    throw new InvalidOperationException(
                        $"Failed to assign Admin role: {errors}");
                }
            }
        }
        // Create the assignment-required Admin account
        var assignmentAdminEmail =
            builder.Configuration["AssignmentAdmin:Email"];

        var assignmentAdminPassword =
            builder.Configuration["AssignmentAdmin:Password"];

        if (!string.IsNullOrWhiteSpace(assignmentAdminEmail))
        {
            if (string.IsNullOrWhiteSpace(assignmentAdminPassword))
            {
                throw new InvalidOperationException(
                    "Assignment Admin password is not configured.");
            }

            var assignmentAdmin =
                await userManager.FindByEmailAsync(assignmentAdminEmail);

            if (assignmentAdmin == null)
            {
                assignmentAdmin = new ApplicationUser
                {
                    UserName = assignmentAdminEmail,
                    Email = assignmentAdminEmail,
                    FullName = "Assignment Administrator",
                    EmailConfirmed = true
                };

                var passwordHasher = scope.ServiceProvider
                    .GetRequiredService<IPasswordHasher<ApplicationUser>>();

                assignmentAdmin.PasswordHash =
                    passwordHasher.HashPassword(
                        assignmentAdmin,
                        assignmentAdminPassword);

                var createResult =
                    await userManager.CreateAsync(assignmentAdmin);

                if (!createResult.Succeeded)
                {
                    var errors = string.Join("; ",
                        createResult.Errors.Select(e => e.Description));

                    throw new InvalidOperationException(
                        $"Failed to create Assignment Admin: {errors}");
                }
            }

            if (!await userManager.IsInRoleAsync(assignmentAdmin, "Admin"))
            {
                var roleResult =
                    await userManager.AddToRoleAsync(assignmentAdmin, "Admin");

                if (!roleResult.Succeeded)
                {
                    var errors = string.Join("; ",
                        roleResult.Errors.Select(e => e.Description));

                    throw new InvalidOperationException(
                        $"Failed to assign Assignment Admin role: {errors}");
                }
            }
        }
    }
}


// Middleware
if (app.Environment.IsDevelopment())
{
    app.UseMigrationsEndPoint();
}
else
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();
// Map REST API controllers
app.MapControllers();
app.MapMcp("/mcp").RequireAuthorization();


app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.MapRazorPages()
    .WithStaticAssets();

app.Run();
