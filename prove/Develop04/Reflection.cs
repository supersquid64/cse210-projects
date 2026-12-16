
class Reflecting : Activity
{
    private List<string> _prompts;
    private List<string> _reflectPrompts;
    public Reflecting(List<string> prompts, List<string> reflectPrompts) : base("Reflecting Activity", "This activity will help you to reflect on times you overcame chalanges and showed streangth so you can recognize your capabilities.")
    {
        _prompts = prompts;
        _reflectPrompts = reflectPrompts;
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
        Console.WriteLine("Consider the following prompt:\n");
        Console.WriteLine(GetRandomPrompt());
        Console.WriteLine("\nWhen you are ready to continue press enter.\n");
        Console.ReadLine();
        Console.WriteLine("Now ponder each of the follow up questions as they relate to this experience.\nYou may begin in: ");
        base.Countdown(5);
        Console.Clear();

        List<string> remainingPrompts = new List<string>(_reflectPrompts);
        Random random = new Random();
        int loops = (int)Math.Ceiling(base.GetDuration() / 10.0);
        for (int i = 0; i < loops && remainingPrompts.Count > 0; i++)
        {
            int index = random.Next(remainingPrompts.Count);
            Console.WriteLine(remainingPrompts[index]);
            remainingPrompts.RemoveAt(index);
            base.ShowSpinner(10);
        }
        base.Epilogue();
    }
}