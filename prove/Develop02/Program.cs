using System;

class Program
{
    static void Main(string[] args)
    {
        Menu menu = new Menu();
        while (true)
        {
            Console.WriteLine("Select an action");
            Console.WriteLine("1. Save Journal");
            Console.WriteLine("2. Load Journal");
            Console.WriteLine("3. Write New Entry");
            Console.WriteLine("4. Read All Entries");
            Console.WriteLine("5. Clear All Entries");
            Console.WriteLine("6. Quit");
            string action = Console.ReadLine();

            if (action == "1")
            {
                menu._save();
            }
            else if (action == "2")
            {
                menu._load();
            }
            else if (action == "3")
            {
                menu._write();
            }
            else if (action == "4")
            {
                menu._read();
            }
            else if (action == "5")
            {
                menu._clear();
            }
            else if (action == "6")
            {
                menu._quit();
            }
            else
            {
                Console.WriteLine("Invalid selection, select one of the listed options");
            }
        }
    }
}
//I added an aditional clear option that allowed you to clear what was on the journal list
//I also added a quit option, and made sure the clear and quit double cheacked with users