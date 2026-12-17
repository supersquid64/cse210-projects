
public class EternalGoal : Goal
{
    public EternalGoal(string title, string description, int points) : base(title, description, points)
    {
        
    }
    public EternalGoal(string title, string description, int points, bool completed) : base(title, description, points)
    {
        base.SetCompleted(completed);
    }
    public override void Display()
    {
        Console.WriteLine($"Eternal Goal: {base.GetTitle()} ({base.GetPoints()} points)\n{base.GetDescription()} [ ]");
    }
    public override string GetSaveString()
    {
        return $"EternalGoal|{base.GetTitle()}|{base.GetPoints()}|{base.GetDescription()}|{base.GetCompleted()}";
    }
    public override int GoalCompleat()
    {
        return base.GetPoints();
    }
}