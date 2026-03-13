using WebApplication2.Data;
using WebApplication2.Models;
using WebApplication2.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace WebApplication2.Services
{
    public class UserManagementService : IUserManagementService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<ApplicationRole> _roleManager;
        private readonly ApplicationDbContext _context;

        public UserManagementService(
            UserManager<ApplicationUser> userManager,
            RoleManager<ApplicationRole> roleManager,
            ApplicationDbContext context)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _context = context;
        }

        public async Task<UserListViewModel> GetAllUsersAsync(int pageNumber = 1, int pageSize = 10)
        {
            var query = _userManager.Users.AsQueryable();
            var totalCount = await query.CountAsync();
            var users = await query.OrderByDescending(u => u.CreatedDate).Skip((pageNumber - 1) * pageSize).Take(pageSize).ToListAsync();
            var userViewModels = new List<UserManagementViewModel>();
            
            foreach (var user in users)
            {
                var roles = await _userManager.GetRolesAsync(user);
                userViewModels.Add(new UserManagementViewModel
                {
                    Id = user.Id,
                    FullName = user.FullName,
                    Email = user.Email,
                    PhoneNumber = user.PhoneNumber,
                    Department = user.Department,
                    IsActive = user.IsActive,
                    CreatedDate = user.CreatedDate,
                    Roles = roles.ToList()
                });
            }
            
            return new UserListViewModel { Users = userViewModels, TotalCount = totalCount, PageNumber = pageNumber, PageSize = pageSize };
        }

        public async Task<UserManagementViewModel?> GetUserByIdAsync(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null) return null;
            
            var roles = await _userManager.GetRolesAsync(user);
            return new UserManagementViewModel
            {
                Id = user.Id,
                FullName = user.FullName,
                Email = user.Email,
                PhoneNumber = user.PhoneNumber,
                Department = user.Department,
                IsActive = user.IsActive,
                CreatedDate = user.CreatedDate,
                Roles = roles.ToList()
            };
        }

        public async Task<(bool, string)> CreateUserAsync(CreateUserViewModel model)
        {
            var existingUser = await _userManager.FindByEmailAsync(model.Email);
            if (existingUser != null)
                return (false, "Email already exists");

            var user = new ApplicationUser
            {
                UserName = model.Email,
                Email = model.Email,
                FullName = model.FullName,
                PhoneNumber = model.PhoneNumber,
                Department = model.Department,
                IsActive = true,
                CreatedDate = DateTime.UtcNow,
                EmailConfirmed = true
            };

            var result = await _userManager.CreateAsync(user, model.Password);
            if (!result.Succeeded)
            {
                var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                return (false, $"Failed: {errors}");
            }

            if (model.SelectedRoles.Count > 0)
            {
                var roleNames = await _context.Roles
                    .Where(r => model.SelectedRoles.Contains(r.Id))
                    .Select(r => r.Name)
                    .ToListAsync();

                await _userManager.AddToRolesAsync(user, roleNames!);
            }

            return (true, "User created successfully");
        }

        public async Task<(bool, string)> UpdateUserAsync(string userId, EditUserViewModel model)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
                return (false, "User not found");

            user.FullName = model.FullName;
            user.PhoneNumber = model.PhoneNumber;
            user.Department = model.Department;
            user.IsActive = model.IsActive;

            var result = await _userManager.UpdateAsync(user);
            if (!result.Succeeded)
            {
                var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                return (false, $"Failed: {errors}");
            }

            var currentRoles = await _userManager.GetRolesAsync(user);
            await _userManager.RemoveFromRolesAsync(user, currentRoles);

            if (model.SelectedRoles.Count > 0)
            {
                var roleNames = await _context.Roles
                    .Where(r => model.SelectedRoles.Contains(r.Id))
                    .Select(r => r.Name)
                    .ToListAsync();

                await _userManager.AddToRolesAsync(user, roleNames!);
            }

            return (true, "User updated successfully");
        }

        public async Task<(bool, string)> DeleteUserAsync(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
                return (false, "User not found");

            var result = await _userManager.DeleteAsync(user);
            if (!result.Succeeded)
            {
                var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                return (false, $"Failed: {errors}");
            }

            return (true, "User deleted successfully");
        }
    }
}
