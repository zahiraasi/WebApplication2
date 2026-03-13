using WebApplication2.Models;
using WebApplication2.ViewModels;

namespace WebApplication2.Services
{
    public interface IDashboardService
    {
        Task<DashboardViewModel> GetDashboardDataAsync(string userId);
    }

    public class DashboardService : IDashboardService
    {
        private readonly IUserService _userService;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public DashboardService(IUserService userService, IHttpContextAccessor httpContextAccessor)
        {
            _userService = userService;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<DashboardViewModel> GetDashboardDataAsync(string userId)
        {
            var user = await _userService.GetUserByIdAsync(userId);
            var userRoles = await _userService.GetUserRolesAsync(userId);
            var userRole = userRoles.FirstOrDefault() ?? "User";

            var dashboard = new DashboardViewModel
            {
                UserName = user?.FullName ?? "User",
                UserRole = userRole,
                ProfilePhoto = user?.ProfilePhoto,
                TotalDoctors = 15,
                TotalNurses = 25,
                TotalPatients = 200,
                TotalAppointments = 45,
                TodayAppointments = 8,
                RecentActivities = GetSampleActivities()
            };

            return dashboard;
        }

        private List<ActivityLog> GetSampleActivities()
        {
            return new List<ActivityLog>
            {
                new ActivityLog { Activity = "New patient registered", Timestamp = DateTime.UtcNow.AddMinutes(-15), Icon = "user-plus" },
                new ActivityLog { Activity = "Appointment scheduled", Timestamp = DateTime.UtcNow.AddMinutes(-45), Icon = "calendar" },
                new ActivityLog { Activity = "Medical record updated", Timestamp = DateTime.UtcNow.AddHours(-2), Icon = "file-medical" }
            };
        }
    }
}
