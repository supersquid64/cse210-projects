using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;

public class Entry
{
    public string date { get; set; }
    public string prompt { get; set; }
    public string response { get; set; }
    public DateTime today = DateTime.Today;
    
    public void _date()
    {
        date = today.ToString("MM/dd/yyyy");
        Console.WriteLine(date);
    }
    public void _prompt()
    {
        List<string> prompts = new List<string>
    {
        "What stood out to me today?",
        "What did I learn about myself recently?",
        "What am I looking forward to?",
        "What is something I wish I had done differently today?",
        "What made me think today?",
        "What am I grateful for right now?"
    };

        int random_prompt = Random.Shared.Next(6);
        prompt = prompts[random_prompt];
        Console.WriteLine(prompt);
    }
    public void _response()
    {
        Console.WriteLine("(Respond Here)");
        response = Console.ReadLine();
    }

    public void _entry()
    {
        _date();
        _prompt();
        _response();
    }

    public void Display()
    {
        Console.WriteLine(date);
        Console.WriteLine(prompt);
        Console.WriteLine(response);
    }
}