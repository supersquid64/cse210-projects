using System;

class Program
{
    static void Main(string[] args)
    {
        Menu menu = new Menu();
        bool running = true;
        while(running == true)
        {
            if(menu.GetLevel() == 20)
            {
                Console.WriteLine($"\nLevel 20 - MAX LEVEL!");
                Console.WriteLine($"Total Points: {menu.GetTotalPoints()}");
            }
            else
            {
                Console.WriteLine($"\nLevel {menu.GetLevel()}");
                Console.WriteLine($"Points: {menu.GetLevelProgress()}/{menu.GetPointsForNextLevel()}");
            }
            Console.WriteLine("What would you like to do?");
            Console.WriteLine("1. Display Goals");
            Console.WriteLine("2. Add Goal");
            Console.WriteLine("3. Complete Goal");
            Console.WriteLine("4. Save Goals");
            Console.WriteLine("5. Load Goals");
            Console.WriteLine("6. Quit");
            int choice = Convert.ToInt32(Console.ReadLine());

            if(choice == 1)
            {
                menu._displayGoals();
            }
            else if(choice == 2)
            {
                menu._addGoal();
            }
            else if(choice == 3)
            {
                menu._completeGoal();
            }
            else if(choice == 4)
            {
                menu._save();
            }
            else if(choice == 5)
            {
                menu._load();
            }
            else if(choice == 6)
            {
                Environment.Exit(0);
            }
        }
    }
}