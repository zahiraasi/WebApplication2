using Microsoft.AspNetCore.Identity;
using WebApplication2.Data;
using WebApplication2.Models;

namespace WebApplication2.Seeds
{
    public static class DatabaseSeeder
    {
        public static async Task SeedAsync(IServiceProvider serviceProvider)
        {
            using var scope = serviceProvider.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<ApplicationRole>>();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

            // Ensure database is created
            await context.Database.EnsureCreatedAsync();

            // Seed roles
            var roles = new[]
            {
                new ApplicationRole { Name = "SuperAdmin", NormalizedName = "SUPERADMIN", Description = "Full system access", IsActive = true, Id = Guid.NewGuid().ToString() },
                new ApplicationRole { Name = "Admin", NormalizedName = "ADMIN", Description = "Manage users and reports", IsActive = true, Id = Guid.NewGuid().ToString() },
                new ApplicationRole { Name = "Doctor", NormalizedName = "DOCTOR", Description = "Patient and appointment access", IsActive = true, Id = Guid.NewGuid().ToString() },
                new ApplicationRole { Name = "Nurse", NormalizedName = "NURSE", Description = "Patient access only", IsActive = true, Id = Guid.NewGuid().ToString() },
                new ApplicationRole { Name = "Receptionist", NormalizedName = "RECEPTIONIST", Description = "Appointment and billing access", IsActive = true, Id = Guid.NewGuid().ToString() },
                new ApplicationRole { Name = "Patient", NormalizedName = "PATIENT", Description = "Own records only", IsActive = true, Id = Guid.NewGuid().ToString() }
            };

            foreach (var role in roles)
            {
                if (!context.Roles.Any(r => r.Name == role.Name))
                {
                    await roleManager.CreateAsync(role);
                }
            }

            await context.SaveChangesAsync();

            // Seed departments
            if (!context.Departments.Any())
            {
                var departments = new[]
                {
                    new Department { Name = "Cardiology", Description = "Heart and cardiovascular diseases", IsActive = true },
                    new Department { Name = "Neurology", Description = "Nervous system disorders", IsActive = true },
                    new Department { Name = "Orthopedics", Description = "Bone and joint disorders", IsActive = true },
                    new Department { Name = "General Medicine", Description = "General medical care", IsActive = true },
                    new Department { Name = "Emergency", Description = "Emergency and trauma care", IsActive = true }
                };

                context.Departments.AddRange(departments);
                await context.SaveChangesAsync();
            }

            // Seed users
            var users = new[]
            {
                new { Email = "superadmin@hospital.com", FullName = "Super Administrator", Role = "SuperAdmin", Department = "General Medicine" },
                new { Email = "admin@hospital.com", FullName = "Hospital Administrator", Role = "Admin", Department = "General Medicine" },
                new { Email = "doctor@hospital.com", FullName = "Dr. John Smith", Role = "Doctor", Department = "Cardiology" },
                new { Email = "nurse@hospital.com", FullName = "Sarah Johnson", Role = "Nurse", Department = "Cardiology" },
                new { Email = "receptionist@hospital.com", FullName = "Emily Davis", Role = "Receptionist", Department = "General Medicine" },
                new { Email = "patient@hospital.com", FullName = "Michael Brown", Role = "Patient", Department = "General Medicine" }
            };

            foreach (var userData in users)
            {
                if (await userManager.FindByEmailAsync(userData.Email) == null)
                {
                    var user = new ApplicationUser
                    {
                        UserName = userData.Email,
                        Email = userData.Email,
                        EmailConfirmed = true,
                        FullName = userData.FullName,
                        Department = userData.Department,
                        IsActive = true,
                        CreatedDate = DateTime.UtcNow
                    };

                    var result = await userManager.CreateAsync(user, "Admin@123");
                    if (result.Succeeded)
                    {
                        await userManager.AddToRoleAsync(user, userData.Role);
                    }
                }
            }

            await context.SaveChangesAsync();
        }
    }
}
