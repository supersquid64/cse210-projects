
using System.ComponentModel;

class SimpleGoal : Goal
{
    public SimpleGoal(string title, string description, int points) : base(title, description, points)
    {
        
    }
    public SimpleGoal(string title, string description, int points, bool completed) : base(title, description, points)
    {
        base.SetCompleted(completed);
    }
    public override void Display()
    {
        string checkBox;
        if(base.GetCompleted() == true)
        {
            checkBox = "[x]";
        }
        else
        {
            checkBox = "[ ]";
        }
        Console.WriteLine($"Simple Goal: {base.GetTitle()} ({base.GetPoints()} points) {checkBox}\n{base.GetDescription()}");
    }
    public override int GoalCompleat()
    {
        if(base.GetCompleted() == false)
        {
            base.SetCompleted(true);
            return base.GetPoints();
        }
        return 0;
    }
    public override string GetSaveString()
    {
        return $"SimpleGoal|{base.GetTitle()}|{base.GetPoints()}|{base.GetDescription()}|{base.GetCompleted()}";
    }
}