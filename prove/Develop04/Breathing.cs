
class Breathing : Activity
{
    public Breathing() : base("Breathing Activity", "To help you relax please follow the activity breathing in and out slowly.")
    {
    }
    public override void Activate()
    {
        base.Prologue();
        int loops = (int)Math.Ceiling(base.GetDuration() / 10.0);
        for (int i = 0; i < loops; i++)
        {
            GetReady();
            Console.WriteLine("\nBreath in.");
            base.Countdown(4);
            Console.WriteLine("\nBreath out.");
            base.Countdown(6);
        }
        base.Epilogue();
    }
}