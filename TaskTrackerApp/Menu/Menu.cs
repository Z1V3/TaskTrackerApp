using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace TaskTrackerApp.Menu
{
    public class Menu
    {
        private readonly string _title;
        private readonly List<MenuOption> _options;
        private bool _isExiting = false;
        private bool _isSubMenu = false;
        
        public Menu(string title, List<MenuOption> options)
        {
            _title = title;
            _options = options;
        }

        public Menu(string title, List<MenuOption> options, bool isSubMenu)
        {
            _title = title;
            _options = options;
            _isSubMenu = isSubMenu;
        }

        public void ShowMenu()
        {
            do
            {
                Console.Clear();
                Console.WriteLine($"-{_title}-\n");
                for(int i=0; i< _options.Count; i++)
                {
                    Console.WriteLine($"{i+1}. {_options[i].Text}");
                }

                int exitIndex = _options.Count+1;
                if(!_isSubMenu)
                    Console.WriteLine($"{exitIndex}. Exit");
                else
                    Console.WriteLine($"{exitIndex}. Back");

                int? choice = ReadSelection(exitIndex);
                if (choice.HasValue)
                {
                    if(choice.Value == exitIndex)
                    {
                        _isExiting = true;
                    }
                    else if(choice.Value >= 1 && choice.Value <= _options.Count)
                    {
                        _options[choice.Value - 1].Action.Execute();
                    }
                    else
                    {
                        Console.WriteLine("Invalid option.");
                        Console.ReadKey();
                    }
                }
                else
                {
                    Console.WriteLine("Invalid input.");
                    Console.ReadKey();
                }
            }while (!_isExiting);
        }

        public void SetExiting(bool exiting)
        {
            _isExiting = exiting;
        }

        private int? ReadSelection(int maxChoice)
        {
            Console.Write("\nYour option:");
            string? userInput = Console.ReadLine();

            if(Int32.TryParse(userInput, out int choice) && choice <= maxChoice && choice > 0)
            {
                return choice;
            }
            return null;
        }
    }
}
