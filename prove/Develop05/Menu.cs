using System.Text.Json;
public class Menu
{
    int _totalPoints;
    private string json;
    List<Goal> _goals = new List<Goal>();
    public void _save()
    {
        List<string> saveGoals = new List<string>();
        saveGoals.Add(_totalPoints.ToString());
        foreach(Goal goal in _goals)
        {
            saveGoals.Add(goal.GetSaveString());
        }
        Console.WriteLine("Name your goal list (use _ in place of spaces)");
        string filename = Console.ReadLine();
        json = JsonSerializer.Serialize(saveGoals);
        File.WriteAllText(filename + ".json", json);
    }
    public void _load()
    {
        Console.WriteLine("What file would you like to load?");
        string filename = Console.ReadLine();
        string json = File.ReadAllText(filename + ".json");
        List<string> saveGoals = JsonSerializer.Deserialize<List<string>>(json);
        _goals.Clear();
        _totalPoints = Convert.ToInt32(saveGoals[0]);

        foreach (string goal in saveGoals.Skip(1))
        {
            string[] parts = goal.Split('|');
            if (parts[0] == "SimpleGoal")
            {
                SimpleGoal simple = new SimpleGoal(parts[1], parts[3], Convert.ToInt32(parts[2]), Convert.ToBoolean(parts[4]));
                _goals.Add(simple);
            }
            else if (parts[0] == "ChecklistGoal")
            {
                ChecklistGoal checklist = new ChecklistGoal(parts[1], parts[3], Convert.ToInt32(parts[2]), Convert.ToInt32(parts[4]), Convert.ToInt32(parts[5]), Convert.ToInt32(parts[6]), Convert.ToBoolean(parts[7]));
                _goals.Add(checklist);
            }
            else if (parts[0] == "EternalGoal")
            {
                EternalGoal eternal = new EternalGoal(parts[1], parts[3], Convert.ToInt32(parts[2]), Convert.ToBoolean(parts[4]));
                _goals.Add(eternal);
            }
        }
    }
    public void _displayGoals()
    {
        int number = 1;
        foreach(Goal goal in _goals)
        {
            Console.Write($"{number}. ");
            goal.Display();
            number++;
        }
    }
    public void _addGoal()
    {
        Console.WriteLine("What type of goal would you like to add?");
        Console.WriteLine("1. Simple Goal");
        Console.WriteLine("2. Eternal Goal");
        Console.WriteLine("3. Checklist Goal");
        int choice = Convert.ToInt32(Console.ReadLine());

        Console.WriteLine("What is the title of your goal?");
        string title = Console.ReadLine();
        Console.WriteLine("What is the description of your goal?");
        string description = Console.ReadLine();
        Console.WriteLine("How many points is this goal worth?");
        int points = Convert.ToInt32(Console.ReadLine());

        if(choice == 1)
        {
            _goals.Add(new SimpleGoal(title, description, points));
        }
        else if(choice == 2)
        {
            _goals.Add(new EternalGoal(title, description, points));
        }
        else if(choice == 3)
        {
            Console.WriteLine("How many bonus points will you earn when completing this goal?");
            int bonusPoints = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("How many times must you complete this goal?");
            int goalLength = Convert.ToInt32(Console.ReadLine());
            _goals.Add(new ChecklistGoal(title, description, points, bonusPoints, goalLength));
        }
    }
    public void _completeGoal()
    {
        _displayGoals();
        Console.WriteLine("Which goal did you complete?");
        int choice = Convert.ToInt32(Console.ReadLine());

        if(choice > 0 && choice <= _goals.Count)
        {
            _totalPoints += _goals[choice - 1].GoalCompleat();
            Console.WriteLine("Goal progress updated!");
            Console.WriteLine($"You now have {_totalPoints} points!");
        }
        else
        {
            Console.WriteLine("Invalid goal number.");
        }
    }
    public int GetTotalPoints()
    {
        return _totalPoints;
    }
    private int _getLevelRequirement(int level)
    {
        return (int)Math.Ceiling(500 * Math.Pow(1.35, level - 1));
    }
    public int GetLevel()
    {
        int level = 1;
        int remainingPoints = _totalPoints;

        while(level < 20 && remainingPoints >= _getLevelRequirement(level))
        {
            remainingPoints -= _getLevelRequirement(level);
            level++;
        }

        return level;
    }
    public int GetLevelProgress()
    {
        int level = GetLevel();
        int progress = _totalPoints;

        for(int i = 1; i < level; i++)
        {
            progress -= _getLevelRequirement(i);
        }

        return progress;
    }
    public int GetPointsForNextLevel()
    {
        int level = GetLevel();

        if(level == 20)
        {
            return 0;
        }
        return _getLevelRequirement(level);
    }
}