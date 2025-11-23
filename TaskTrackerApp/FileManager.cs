using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TaskTrackerApp
{
    public class FileManager
    {
        public void SaveToFile(string path)
        {
            Console.WriteLine("Saving to file...");
            Console.WriteLine($"Path: {path}");
        }
    }
}
