using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TaskTrackerApp.Menu.MenuOptions.Task
{
    public class UpdateTaskStatusAction : IMenuAction
    {
        private readonly TaskTracker _tracker;

        public UpdateTaskStatusAction(TaskTracker tracker)
        {
            _tracker = tracker;
        }

        public void Execute()
        {
            Console.WriteLine("Update a task");
            Console.Write("Enter task ID for updating: ");

            int taskId;
            Int32.TryParse(Console.ReadLine(), out taskId);

            Console.WriteLine("0 - Inactive , 1 - Active, 2 - Finished");
            Console.WriteLine("Enter the status code for the task:");

            int newTaskStatus;
            Int32.TryParse(Console.ReadLine(), out newTaskStatus);

            if(_tracker.UpdateTaskStatus(taskId, newTaskStatus) == -1)
            {
                Console.WriteLine($"Task with ID {taskId} not found");
            }
            else
            {
                Console.WriteLine("Task status updated");
            }
        }
    }
}
