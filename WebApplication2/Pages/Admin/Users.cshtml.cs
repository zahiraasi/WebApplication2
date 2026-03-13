using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Authorization;
using WebApplication2.ViewModels;
using WebApplication2.Services;

namespace WebApplication2.Pages.Admin
{
    [Authorize(Roles = "SuperAdmin,Admin")]
    public class UsersModel : PageModel
    {
        private readonly IUserManagementService _userManagementService;

        public UsersModel(IUserManagementService userManagementService)
        {
            _userManagementService = userManagementService;
        }

        public List<UserManagementViewModel> Users { get; set; } = new();
        public int TotalCount { get; set; }
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;

        public async Task OnGetAsync(int pageNumber = 1)
        {
            try
            {
                var result = await _userManagementService.GetAllUsersAsync(pageNumber, PageSize);
                Users = result.Users;
                TotalCount = result.TotalCount;
                PageNumber = pageNumber;
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Error loading users: {ex.Message}";
            }
        }
    }
}
