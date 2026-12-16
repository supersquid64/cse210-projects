
using System.ComponentModel.DataAnnotations;

public class Activity
{
    private string _name;
    private string _description;
    private int _duration;

    public Activity(string name, string description)
    {
        _name = name;
        _description = description;
    }
    public void Prologue()
    {
        Console.Clear();
        Console.WriteLine($"Welcome to the {_name}.\n");
        Console.WriteLine(_description);
        Console.WriteLine("\nIn seconds, about how long would you like the activity to take?");
        string duration = Console.ReadLine();
        _duration = Convert.ToInt32(duration);
        Console.Clear();
    }
    public void Epilogue()
    {
        string time = _duration.ToString();
        Console.WriteLine("Well Done!");
        Console.WriteLine("");
        Console.WriteLine($"You have compleasted {time} seconds of {_name}!");
        ShowSpinner(5);
        Console.Clear();
    }
    public void ShowSpinner(int spinLength)
    {
        string[] frames = {"|", "/", "-", "\\"};
        DateTime endTime = DateTime.Now.AddSeconds(spinLength);
        int i = 0;
        
        while(DateTime.Now < endTime)
        {
            Console.Write(frames[i]);
            Thread.Sleep(125);
            Console.Write("\b");
            i = (i+1) % frames.Length;
        }
    }
    public int GetDuration()
    {
        return _duration;
    }
    public void Countdown(int length)
    {
        DateTime endTime = DateTime.Now.AddSeconds(length);
        int i = length;
        
        while(DateTime.Now < endTime)
        {
            Console.Write(i);
            Thread.Sleep(1000);
            Console.Write("\b");
            i = i-1;
        }
    }
    public void GetReady()
    {
        Console.WriteLine("Get Ready...\n");
        ShowSpinner(5);
    }
    public virtual void Activate()
    {
        
    }
}