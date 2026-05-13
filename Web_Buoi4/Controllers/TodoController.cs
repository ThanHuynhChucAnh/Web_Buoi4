using Microsoft.AspNetCore.Mvc;
using Web_Buoi4.Models;

namespace Web_Buoi4.Controllers
{
    public class TodoController : Controller
    {
       static List<TodoList> todos = new List<TodoList>()
        {
            new TodoList { Id = 1, Name = "Đi chợ", IsCompleted = true },
            new TodoList { Id = 2, Name = "Chơi thể thao", IsCompleted = false },
            new TodoList { Id = 3, Name = "Chơi game", IsCompleted = false },
            new TodoList { Id = 4, Name = "Học bài", IsCompleted = true }
        };

       
        // Hiển thị danh sách
        public IActionResult Index()
        {
            return View(todos);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(TodoList todo)
        {
            if (ModelState.IsValid)
            {
                if (todos.Any(x => x.Id == todo.Id))
                {
                    ModelState.AddModelError("Id", "ID này đã tồn tại, vui lòng nhập số khác!");
                    return View(todo);
                }

                todos.Add(todo);
                return RedirectToAction("Index");
            }
            return View(todo);
        }
        // Detail
        public IActionResult Details(int id)
        {
            var todo = todos.FirstOrDefault(x => x.Id == id);
            if (todo == null) 
                return NotFound(); 
            return View(todo);
        }

        // EDIT
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var todo = todos.FirstOrDefault(x => x.Id == id);

            return View(todo);
        }

        [HttpPost]
        public IActionResult Edit(TodoList todo)
        {
            var oldTodo = todos.FirstOrDefault(x => x.Id == todo.Id);

            oldTodo.Name = todo.Name;
            oldTodo.IsCompleted = todo.IsCompleted;

            return RedirectToAction("Index");
        }

        // DELETE
        [HttpGet]
        public IActionResult Delete(int id)
        {
            var todo = todos.FirstOrDefault(x => x.Id == id);

            return View(todo);
        }

        [HttpPost]
        public IActionResult Delete(TodoList todo)
        {
            var oldTodo = todos.FirstOrDefault(x => x.Id == todo.Id);

            todos.Remove(oldTodo);

            return RedirectToAction("Index");
        }
    }
}

    