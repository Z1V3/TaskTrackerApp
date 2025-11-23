using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TaskTrackerApp.Menu.MenuOptions.File
{
    public class ShowFileMenuAction : IMenuAction
    {
        private readonly TaskTracker _tracker;

        public ShowFileMenuAction(TaskTracker tracker)
        {
            _tracker = tracker;
        }

        public void Execute()
        {

        }
    }
}
