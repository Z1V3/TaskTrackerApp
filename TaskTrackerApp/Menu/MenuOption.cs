using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TaskTrackerApp.Menu
{
    public class MenuOption
    {
        public string Text { get; }
        public IMenuAction Action { get; }

        public MenuOption(string text, IMenuAction action)
        {
            Text = text;
            Action = action;
        }
    }
}
