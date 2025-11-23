using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TaskTrackerApp.Menu.MenuOptions.Task
{
    public class FilterTasksAction : IMenuAction
    {
        private readonly TaskTracker _tracker;
        private int _filter;

        public FilterTasksAction(TaskTracker tracker, int filter)
        {
            _tracker = tracker;
            _filter = filter;
        }

        public void Execute()
        {
            var filteredTasks = _tracker.FilterTasks(_filter);
            Console.Clear();
            Console.WriteLine("--- Filtered tasks ---");
            _tracker.ListTasks(filteredTasks);
            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey(true);
        }
    }
}
