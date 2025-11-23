using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TaskTrackerApp.Menu.MenuOptions.Task
{
    public class AddTaskAction : IMenuAction
    {
        private readonly TaskTracker _tracker;

        public AddTaskAction(TaskTracker tracker)
        {
            _tracker = tracker;
        }

        public void Execute()
        {
            Console.Clear();
            Console.WriteLine("--- Add New Task ---");
            
            Console.Write("Enter task name: ");
            string? name = Console.ReadLine();
            
            Console.Write("Enter task description: ");
            string? description = Console.ReadLine();

            Console.Write("Enter project ID number: ");
            int projectNumber;
            Int32.TryParse(Console.ReadLine(), out projectNumber);
            
            _tracker.AddTask(new TaskTrackerApp.Task(_tracker.GetTaskCount(), name ?? "Untitled Task", description ?? "No description", projectNumber));
            Console.Write($"\nTask '{name}' added. \nPress any key to continue...");
            Console.ReadKey(true);
        }

    }
}
