
class ListActivity : Activity
{
    private List<string> _prompts;
    public ListActivity(List<string> prompts) : base("Listing Activity", "This activity will help you to reflect on posotive events and things in your life by having you list as many as you can.")
    {
        _prompts = prompts;
    }
    public string GetRandomPrompt()
    {
        Random random = new Random();
        int index = random.Next(_prompts.Count);
        return _prompts[index];
    }
    public override void Activate()
    {
        base.Prologue();
        GetReady();
        Console.WriteLine($"List as many responses as you can to the following prompt:\n{GetRandomPrompt()}");
        Console.WriteLine("You may begin in:");
        base.Countdown(5);
        DateTime endTime = DateTime.Now.AddSeconds(base.GetDuration());
        int count = 0;
        while (true)
        {
            Console.WriteLine("> ");
            Console.ReadLine();
            count++;
            if (DateTime.Now >= endTime)
            {
                break;
            }
        }
        Console.WriteLine($"You listed {count} items!");
        base.Epilogue();
    }
}