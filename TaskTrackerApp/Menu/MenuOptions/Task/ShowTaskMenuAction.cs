using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TaskTrackerApp.Menu.MenuOptions.Task
{
    public class ShowTaskMenuAction : IMenuAction
    {
        private readonly TaskTracker _tracker;

        public ShowTaskMenuAction(TaskTracker tracker)
        {
            _tracker = tracker;
        }

        public void Execute()
        {
            var taskMenuOptions = new List<MenuOption>
            {
                new MenuOption("Add task", new AddTaskAction(_tracker)),
                new MenuOption("Update task", new UpdateTaskStatusAction(_tracker)),
                new MenuOption("List all tasks", new ListAllTasksAction(_tracker)),
                new MenuOption("Filter tasks", new ShowFilterTaskMenuAction(_tracker)),
            };

            var taskMenu = new Menu("Task Management", taskMenuOptions, true);

            taskMenu.ShowMenu();
        }
    }
}
