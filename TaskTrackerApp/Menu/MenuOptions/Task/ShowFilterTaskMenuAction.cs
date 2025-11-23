using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TaskTrackerApp.Menu.MenuOptions.Task
{
    public class ShowFilterTaskMenuAction : IMenuAction
    {
        private readonly TaskTracker _tracker;

        public ShowFilterTaskMenuAction(TaskTracker tracker) 
        {
            _tracker = tracker;
        }

        public void Execute()
        {
            var filterTaskMenuOptions = new List<MenuOption>
            {
                new MenuOption("Filter: Inactive", new FilterTasksAction(_tracker, 1)),
                new MenuOption("Filter: Active", new FilterTasksAction(_tracker, 2)),
                new MenuOption("Filter: Finished", new FilterTasksAction(_tracker, 3)),
            };

            var taskMenu = new Menu("Task Management", filterTaskMenuOptions, true);

            taskMenu.ShowMenu();
        }
    }
}
