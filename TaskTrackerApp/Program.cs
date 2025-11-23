using TaskTrackerApp;
using TaskTrackerApp.Menu;
using TaskTrackerApp.Menu.MenuOptions.File;
using TaskTrackerApp.Menu.MenuOptions.Report;
using TaskTrackerApp.Menu.MenuOptions.Task;

public class Program 
{
    public static void Main (string[] args)
    {
        var taskTracker = new TaskTracker();

        var mainMenuOptions = new List<MenuOption>
        {
            new MenuOption("Manage tasks", new ShowTaskMenuAction(taskTracker)),
            new MenuOption("Reports", new ShowReportMenuAction(taskTracker)),
            new MenuOption("Save/Load to file", new ShowFileMenuAction(taskTracker))
        };

        Menu mainMenu = new Menu("Task Tracker App", mainMenuOptions);
        mainMenu.ShowMenu();
    }
}