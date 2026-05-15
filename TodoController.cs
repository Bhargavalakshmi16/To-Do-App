using Microsoft.AspNetCore.Mvc;
using ChronusTodoApp.Models;

namespace ChronusTodoApp.Controllers
{
    public class TodoController : Controller
    {
        private static List<TodoItem> tasks = new List<TodoItem>();

        public IActionResult Index()
        {
            return View(tasks);
        }

        [HttpPost]
        public IActionResult AddTask(string taskName)
        {
            if (!string.IsNullOrWhiteSpace(taskName))
            {
                tasks.Add(new TodoItem
                {
                    Id = tasks.Count + 1,
                    TaskName = taskName,
                    IsCompleted = false
                });
            }

            return RedirectToAction("Index");
        }

        public IActionResult CompleteTask(int id)
        {
            var task = tasks.FirstOrDefault(t => t.Id == id);

            if (task != null)
            {
                task.IsCompleted = true;
            }

            return RedirectToAction("Index");
        }
    }
}
