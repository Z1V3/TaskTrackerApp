using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TaskTrackerApp.Menu.MenuOptions.Task
{
    public class ListAllTasksAction : IMenuAction
    {
        private readonly TaskTracker _tracker;
        public ListAllTasksAction(TaskTracker tracker) 
        {
            _tracker = tracker;
        }

        public void Execute() 
        {
            Console.Clear();
            Console.WriteLine("--- All Tasks ---");
            _tracker.ListAllTasks();
            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey(true);
        }
    }
}
