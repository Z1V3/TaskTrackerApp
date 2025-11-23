using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TaskTrackerApp.Menu.MenuOptions.Report
{
    public class ShowReportMenuAction : IMenuAction
    {
        private readonly TaskTracker _tracker;

        public ShowReportMenuAction(TaskTracker tracker)
        {
            _tracker = tracker;
        }

        public void Execute()
        {

        }
    }
}
