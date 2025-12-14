using Todo_list.Models;
using Todo_list.ViewModels;
using Todo_list.Enums;

namespace Todo_list.Mappers
{
    public class TodoMapper
    {
        
        public static Todo GetTodoFromTodoAddVM(TodoAddVM vm)
        {
            //Todo todo = new Todo();

            //todo.Libelle = vm.Libelle;
            //todo.Description = vm.Description;
            //todo.DateLimite = vm.DateLimite;
            //todo.Status = vm.Statt;
            //todo.CreatedAt = DateTime.Now;

            return new Todo
            {
                Libelle = vm.Libelle,
                Description = vm.Description,
                DateLimite = vm.DateLimite,
                Statut = vm.Statut,
                CreatedAt = DateTime.Now
            };
        }

        public static TodoEditVM GetTodoEditVMFromTodo(Todo todo)
        {
            return new TodoEditVM
            {
                Libelle = todo.Libelle,
                Description = todo.Description,
                DateLimite = todo.DateLimite,
                Statut = todo.Statut.ToString()
            };
            
        }

        public static void UpdateTodoFromTodoEditVM(Todo todo, TodoEditVM vm)
        {
            todo.Libelle = vm.Libelle;
            todo.Description = vm.Description;
            todo.DateLimite = vm.DateLimite;
            todo.Statut = (State)Enum.Parse(typeof(State), vm.Statut);
        }

    }
}
  