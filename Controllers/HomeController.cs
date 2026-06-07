using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using TaskManagerApp.Models;
using TaskManagerApp.Services;
using TaskManagerApp.ViewModels;

namespace TaskManagerApp.Controllers
{
    public class HomeController : Controller
    {
        private readonly ITaskService _taskService;
        private readonly UserManager<ApplicationUser> _userManager;

        public HomeController(ITaskService taskService, UserManager<ApplicationUser> userManager)
        {
            _taskService = taskService;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            if (!User.Identity!.IsAuthenticated)
                return View("Landing");

            var userId = _userManager.GetUserId(User)!;
            var stats = await _taskService.GetDashboardStatsAsync(userId);
            var recentTasks = await _taskService.GetUserTasksAsync(userId);
            var categories = await _taskService.GetUserCategoriesAsync(userId);

            var model = new DashboardViewModel
            {
                TotalTasks = stats.Total,
                TodoTasks = stats.Todo,
                InProgressTasks = stats.InProgress,
                DoneTasks = stats.Done,
                OverdueTasks = stats.Overdue,
                RecentTasks = recentTasks.Take(5).ToList(),
                Categories = categories
            };

            return View("Dashboard", model);
        }
    }
}
