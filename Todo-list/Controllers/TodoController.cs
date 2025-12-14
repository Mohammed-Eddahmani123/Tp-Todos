using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using Todo_list.Filters;
using Todo_list.Mappers;
using Todo_list.Models;
using Todo_list.Services;
using Todo_list.ViewModels;
namespace Todo_list.Controllers
{
    [AuthFilter]
    [ThemeFilter]
    public class TodosController : Controller
    {

        ISessionManagerService session; //Injection de Deendance
        IThemeService theme;

        public TodosController(ISessionManagerService session, IThemeService theme)
        {
            this.session = session;
            this.theme = theme;
        }

        public IActionResult Index()
        {
            List<Todo> list = session.Get<List<Todo>>("todos", HttpContext);
            ViewBag.list = list;
            return View();
        }

        public IActionResult Add()
        {
            return View();

        }

        [HttpPost]
        public IActionResult Add(TodoAddVM model)
        {
            if (!ModelState.IsValid)
            {
                return View(model) ; 
            }
            List<Todo> list;
            if (HttpContext.Session.GetString("todos") == null)
            {
               list = new List<Todo>();
            }
            else
            {
                //J'ai deja des Todos dans la liste
                list = session.Get<List<Todo>>("todos", HttpContext);
            }
            

            Todo todo = TodoMapper.GetTodoFromTodoAddVM(model);

            list.Add(todo);

            //Dependancy Inversion = Injection de dependance + Liaison avec les abstractions 

            session.Add("todos", list, HttpContext);

            return RedirectToAction(nameof(Index), "Todos");
            //2eme param optionnelle puisque on est dans le mm controller
        }

        public IActionResult Delete(Guid id)
        {
            session.Delete<Todo>("todos", id, HttpContext);
            return RedirectToAction(nameof(Index));
        }


        public IActionResult Edit(Guid id)
        {
            var list = session.Get<List<Todo>>("todos", HttpContext);
            var todo = list.FirstOrDefault(x => x.Id == id);

            if (todo == null)
                return NotFound();

            var model = TodoMapper.GetTodoEditVMFromTodo(todo);


            return View(model);
        }

        [HttpPost]
        public IActionResult Edit(TodoEditVM model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var list = session.Get<List<Todo>>("todos", HttpContext);
            var todo = list.FirstOrDefault(x => x.Id == model.Id);

            if (todo != null)
            {
                
                TodoMapper.UpdateTodoFromTodoEditVM(todo, model);

                session.Add("todos", list, HttpContext);
            }

            return RedirectToAction(nameof(Index));
        }

    }
}