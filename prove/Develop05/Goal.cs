
using System.Reflection;

public class Goal
{
    private string _title;
    private string _description;
    private int _points;
    private bool _completed;

    public Goal(string title, string description, int points)
    {
        _title = title;
        _description = description;
        _points = points;
    }
    public virtual void Display()
    {
        
    }
    public virtual string GetSaveString()
    {
        return "";
    }
    public int GetPoints()
    {
        return _points;
    }
    public string GetTitle()
    {
        return _title;
    }
    public string GetDescription()
    {
        return _description;
    }
    public bool GetCompleted()
    {
        return _completed;
    }
    public void SetCompleted(bool completed)
    {
        _completed = completed;
    }
    public virtual int GoalCompleat()
    {
        return 0;
    }
}