using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TaskTrackerApp
{
    public class TaskTracker
    {
        private List<Task> _tasks = new List<Task>();

        public void AddTask(Task task)
        {
            _tasks.Add(task);
        }

        public void ListAllTasks()
        {
            if (_tasks.Count == 0)
            {
                Console.WriteLine("No tasks found.");
                return;
            }

            for (int i = 0; i < _tasks.Count; i++)
            {
                Console.WriteLine($"- [{i + 1}] {_tasks[i]}");
            }
        }

        public void ListTasks(List<Task> tasks)
        {
            if (tasks.Count == 0)
            {
                Console.WriteLine("No tasks found.");
                return;
            }

            for (int i = 0; i < tasks.Count; i++)
            {
                Console.WriteLine($"- [{i + 1}] {tasks[i]}");
            }
        }

        public List<Task> FilterTasks(int filterType)
        {
            switch (filterType)
            {
                case 1:
                    return _tasks.Where(t => t.Status == Status.Inactive).ToList();
                case 2:
                    return _tasks.Where(t => t.Status == Status.Active).ToList();
                case 3:
                    return _tasks.Where(t => t.Status == Status.Finished).ToList();
                default:
                    return new List<Task>();
            }
        }

        public int UpdateTaskStatus(int id, int status)
        {
            Task task = _tasks.First(t => t._id == id);
            if (task == null) return -1;
            if(status == 0) task.Status = Status.Inactive;
            if(status == 1)
            {
                task.Status = Status.Active;
                task.TimeStarted = DateTime.UtcNow;
            }
            if(status == 2)
            {
                task.Status = Status.Finished;
                task.TimeFinished = DateTime.UtcNow;
            }
            return 1;
        }

        public Task GetTaskById(int id)
        {
            return _tasks.First(t => t._id == id);
        }

        public int GetTaskCount()
        {
            return _tasks.Count;
        }

        public void SaveToFile(string path)
        {
            Console.WriteLine($"\nSaving {_tasks.Count} tasks to file path: '{path}' (Mock)...");
        }
    }
}
