using WebApplication2.Data;
using WebApplication2.Models;
using WebApplication2.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace WebApplication2.Services
{
    public class RoleManagementService : IRoleManagementService
    {
        private readonly RoleManager<ApplicationRole> _roleManager;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ApplicationDbContext _context;

        public RoleManagementService(
            RoleManager<ApplicationRole> roleManager,
            UserManager<ApplicationUser> userManager,
            ApplicationDbContext context)
        {
            _roleManager = roleManager;
            _userManager = userManager;
            _context = context;
        }

        public async Task<RoleListViewModel> GetAllRolesAsync(int pageNumber = 1, int pageSize = 10)
        {
            var query = _roleManager.Roles.AsQueryable();
            var totalCount = await query.CountAsync();
            var roles = await query.OrderByDescending(r => r.CreatedDate).Skip((pageNumber - 1) * pageSize).Take(pageSize).ToListAsync();
            var roleViewModels = new List<RoleManagementViewModel>();

            foreach (var role in roles)
            {
                var userCount = await _context.UserRoles.CountAsync(ur => ur.RoleId == role.Id);
                roleViewModels.Add(new RoleManagementViewModel
                {
                    Id = role.Id,
                    Name = role.Name,
                    Description = role.Description,
                    IsActive = role.IsActive,
                    UserCount = userCount,
                    CreatedDate = role.CreatedDate
                });
            }

            return new RoleListViewModel { Roles = roleViewModels, TotalCount = totalCount, PageNumber = pageNumber, PageSize = pageSize };
        }

        public async Task<RoleManagementViewModel?> GetRoleByIdAsync(string roleId)
        {
            var role = await _roleManager.FindByIdAsync(roleId) as ApplicationRole;
            if (role == null)
                return null;

            var userCount = await _context.UserRoles.CountAsync(ur => ur.RoleId == role.Id);

            return new RoleManagementViewModel
            {
                Id = role.Id,
                Name = role.Name,
                Description = role.Description,
                IsActive = role.IsActive,
                UserCount = userCount,
                CreatedDate = role.CreatedDate
            };
        }

        public async Task<(bool, string)> CreateRoleAsync(CreateRoleViewModel model)
        {
            var existingRole = await _roleManager.FindByNameAsync(model.Name);
            if (existingRole != null)
                return (false, "Role already exists");

            var role = new ApplicationRole
            {
                Name = model.Name,
                Description = model.Description,
                IsActive = true,
                CreatedDate = DateTime.UtcNow
            };

            var result = await _roleManager.CreateAsync(role);
            if (!result.Succeeded)
            {
                var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                return (false, $"Failed: {errors}");
            }

            return (true, "Role created successfully");
        }

        public async Task<(bool, string)> UpdateRoleAsync(string roleId, EditRoleViewModel model)
        {
            var role = await _roleManager.FindByIdAsync(roleId) as ApplicationRole;
            if (role == null)
                return (false, "Role not found");

            role.Name = model.Name;
            role.Description = model.Description;
            role.IsActive = model.IsActive;

            var result = await _roleManager.UpdateAsync(role);
            if (!result.Succeeded)
            {
                var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                return (false, $"Failed: {errors}");
            }

            return (true, "Role updated successfully");
        }

        public async Task<(bool, string)> DeleteRoleAsync(string roleId)
        {
            var role = await _roleManager.FindByIdAsync(roleId);
            if (role == null)
                return (false, "Role not found");

            var userCount = await _context.UserRoles.CountAsync(ur => ur.RoleId == roleId);
            if (userCount > 0)
                return (false, $"Cannot delete. {userCount} user(s) assigned");

            var result = await _roleManager.DeleteAsync(role);
            if (!result.Succeeded)
            {
                var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                return (false, $"Failed: {errors}");
            }

            return (true, "Role deleted successfully");
        }
    }
}
