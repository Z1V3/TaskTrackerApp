using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace TaskTrackerApp
{
    public enum Status
    {
        Inactive = 0,
        Active = 1,
        Finished = 2
    };

    public class Task
    {
        public int _id;
        private string _name { get; set; }
        private string _description { get; set; }
        public DateTimeOffset TimeStarted { get; set; }
        public DateTimeOffset TimeFinished { get; set; }
        private double _duration { get; set; }
        private int _projectNumber { get; set; }

        public Status Status { get; set; } = Status.Inactive;

        public Task(int id, string name, string description, int projectNumber) 
        {
            _id = id;
            _name = name;
            _description = description;
            _projectNumber = projectNumber;
        }

        public void CalculateDuration()
        {
            TimeSpan durationUnformatted = TimeStarted - TimeFinished;
            _duration = durationUnformatted.TotalSeconds;
        }

        public override string ToString()
        {
            return $"ID:{_id} {Status} [P{_projectNumber}] {_name}: {_description}\n Time started: {TimeStarted} \n Time finished: {TimeFinished}\n";
        }
    }
}
