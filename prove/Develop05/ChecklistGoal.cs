
using System.Runtime.CompilerServices;

public class ChecklistGoal : Goal
{
    private int _bonusPoints;
    private int _goalLength;
    private int _timesCompleated = 0;
    public ChecklistGoal(string title, string description, int points, int bonusPoints, int goalLength) : base(title, description, points)
    {
        _bonusPoints = bonusPoints;
        _goalLength = goalLength;
    }
    public ChecklistGoal(string title, string description, int points, int bonusPoints, int timesCompleated, int goalLength, bool completed) : base(title, description, points)
    {
        _bonusPoints = bonusPoints;
        _timesCompleated = timesCompleated;
        _goalLength = goalLength;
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
        Console.WriteLine($"Checklist Goal: {base.GetTitle()} ({base.GetPoints()} points each time and {_bonusPoints} points when fully done.) {checkBox} Completed {_timesCompleated}/{_goalLength} times\n{base.GetDescription()}");
    }
    public override int GoalCompleat()
    {
        if(base.GetCompleted() == false)
        {
            _timesCompleated++;
            if(_timesCompleated == _goalLength)
            {
                base.SetCompleted(true);
                return base.GetPoints() + _bonusPoints;
            }
            return base.GetPoints();
        }
        return 0;
    }
    public override string GetSaveString()
    {
        return $"ChecklistGoal|{base.GetTitle()}|{base.GetPoints()}|{base.GetDescription()}|{_bonusPoints}|{_timesCompleated}|{_goalLength}|{base.GetCompleted()}";
    }
}