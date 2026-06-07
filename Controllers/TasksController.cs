using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using TaskManagerApp.Models;
using TaskManagerApp.Services;
using TaskManagerApp.ViewModels;

namespace TaskManagerApp.Controllers
{
    [Authorize]
    public class TasksController : Controller
    {
        private readonly ITaskService _taskService;
        private readonly UserManager<ApplicationUser> _userManager;

        public TasksController(ITaskService taskService, UserManager<ApplicationUser> userManager)
        {
            _taskService = taskService;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index(Models.TaskStatus? status, int? categoryId)
        {
            var userId = _userManager.GetUserId(User)!;
            var tasks = await _taskService.GetUserTasksAsync(userId, status, categoryId);
            var categories = await _taskService.GetUserCategoriesAsync(userId);

            ViewBag.Categories = categories;
            ViewBag.CurrentStatus = status;
            ViewBag.CurrentCategory = categoryId;
            return View(tasks);
        }

        public async Task<IActionResult> Create()
        {
            var userId = _userManager.GetUserId(User)!;
            var categories = await _taskService.GetUserCategoriesAsync(userId);
            ViewBag.Categories = new SelectList(categories, "Id", "Name");
            return View(new TaskViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(TaskViewModel model)
        {
            if (!ModelState.IsValid)
            {
                var userId2 = _userManager.GetUserId(User)!;
                ViewBag.Categories = new SelectList(await _taskService.GetUserCategoriesAsync(userId2), "Id", "Name");
                return View(model);
            }

            var userId = _userManager.GetUserId(User)!;
            var task = new TaskItem
            {
                Title = model.Title,
                Description = model.Description,
                Status = model.Status,
                Priority = model.Priority,
                DueDate = model.DueDate,
                CategoryId = model.CategoryId,
                UserId = userId
            };

            await _taskService.CreateTaskAsync(task);
            TempData["Success"] = "Task created successfully!";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var userId = _userManager.GetUserId(User)!;
            var task = await _taskService.GetTaskByIdAsync(id, userId);
            if (task == null) return NotFound();

            var categories = await _taskService.GetUserCategoriesAsync(userId);
            ViewBag.Categories = new SelectList(categories, "Id", "Name", task.CategoryId);

            var model = new TaskViewModel
            {
                Id = task.Id,
                Title = task.Title,
                Description = task.Description,
                Status = task.Status,
                Priority = task.Priority,
                DueDate = task.DueDate,
                CategoryId = task.CategoryId
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, TaskViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var userId = _userManager.GetUserId(User)!;
            var task = new TaskItem
            {
                Id = id,
                Title = model.Title,
                Description = model.Description,
                Status = model.Status,
                Priority = model.Priority,
                DueDate = model.DueDate,
                CategoryId = model.CategoryId,
                UserId = userId
            };

            var result = await _taskService.UpdateTaskAsync(task);
            if (result == null) return NotFound();

            TempData["Success"] = "Task updated successfully!";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var userId = _userManager.GetUserId(User)!;
            await _taskService.DeleteTaskAsync(id, userId);
            TempData["Success"] = "Task deleted.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> UpdateStatus(int id, Models.TaskStatus status)
        {
            var userId = _userManager.GetUserId(User)!;
            var task = await _taskService.GetTaskByIdAsync(id, userId);
            if (task == null) return NotFound();

            task.Status = status;
            await _taskService.UpdateTaskAsync(task);
            return Ok();
        }
    }
}
