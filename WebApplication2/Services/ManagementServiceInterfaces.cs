using WebApplication2.ViewModels;

namespace WebApplication2.Services
{
    public interface IUserManagementService
    {
        Task<UserListViewModel> GetAllUsersAsync(int pageNumber = 1, int pageSize = 10);
        Task<UserManagementViewModel?> GetUserByIdAsync(string userId);
        Task<(bool, string)> CreateUserAsync(CreateUserViewModel model);
        Task<(bool, string)> UpdateUserAsync(string userId, EditUserViewModel model);
        Task<(bool, string)> DeleteUserAsync(string userId);
    }

    public interface IRoleManagementService
    {
        Task<RoleListViewModel> GetAllRolesAsync(int pageNumber = 1, int pageSize = 10);
        Task<RoleManagementViewModel?> GetRoleByIdAsync(string roleId);
        Task<(bool, string)> CreateRoleAsync(CreateRoleViewModel model);
        Task<(bool, string)> UpdateRoleAsync(string roleId, EditRoleViewModel model);
        Task<(bool, string)> DeleteRoleAsync(string roleId);
    }
}
