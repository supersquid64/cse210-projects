using System;

class Program
{
    static Breathing breathingActivity = new Breathing();
    static ListActivity listingActivity = new ListActivity(new List<string> {"Who are people that you appreciate?", "What are personal strengths of yours?", "Who are people that you have helped this week?", "When have you felt the Holy Ghost this month?", "Who are some of your personal heroes?"});
    static Reflecting reflectionActivity = new Reflecting(new List<string> { "Think of a time when you stood up for someone else.", "Think of a time when you did something really difficult.", "Think of a time when you helped someone in need.", "Think of a time when you did something truly selfless." }, new List<string> { "Why was this experience meaningful to you?", "Have you ever done anything like this before?", "How did you get started?", "How did you feel when it was complete?", "What made this time different than other times when you were not as successful?", "What is your favorite thing about this experience?", "What could you learn from this experience that applies to other situations?", "What did you learn about yourself through this experience?", "How can you keep this experience in mind in the future?" });
    static void Main(string[] args)
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("Select an option\n1) Start Breathing Activity\n2) Start Reflection Activity\n3) Start Listing Activity\n4) Quit");
            string choice = Console.ReadLine();
            if(choice == "1")
            {
                breathingActivity.Activate();
            }else if(choice == "2")
            {
                reflectionActivity.Activate();
            }else if(choice == "3")
            {
                listingActivity.Activate();
            }else if(choice == "4")
            {
                Console.WriteLine("Are you sure you want to quit?\n1) Yes\n2) No");
                string areYouSure = Console.ReadLine();
                while(true)
                {
                    if(areYouSure == "1")
                    {
                        Environment.Exit(0);
                    }
                    else if (areYouSure == "2")
                    {
                        break;
                    }
                    else
                    {
                        Console.Clear();
                        Console.WriteLine("Invalid selection");
                        Thread.Sleep(2000);
                    }
                }
            }
            else
            {
                Console.Clear();
                Console.WriteLine("Invalid selection");
                Thread.Sleep(2000);
            }
        }
    }
}