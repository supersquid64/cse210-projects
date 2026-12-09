using System.Text.Json;
public class Menu
{
    Journal journal = new Journal();
    string json;
    public void _save()
    {
        Console.WriteLine("Name your journal (use _ in place of spaces)");
        string filename = Console.ReadLine();
        json = JsonSerializer.Serialize(journal._entries);
        File.WriteAllText(filename + ".json", json);
    }
public void _load()
{
    Console.WriteLine("What is the name of the journal you want to load?");
    string filename = Console.ReadLine();

    if (File.Exists(filename + ".json"))
    {
        json = File.ReadAllText(filename + ".json");

        journal._entries = JsonSerializer.Deserialize<List<Entry>>(json);

        Console.WriteLine($"{filename} has been loaded");
    }
    else
    {
        Console.WriteLine($"No journal named {filename} exists");
    }
}
    public void _write()
    {
        journal.AddEntry();
    }
    public void _read()
    {
        journal.Display();
    }
    public void _clear()
    {
        while (true)
        {
            Console.WriteLine("Are you sure you want to clear your journal? All unsaved progress will be deleated.");
            Console.WriteLine("1. Yes");
            Console.WriteLine("2. No");

            string answer = Console.ReadLine();

            if (answer == "2")
            {
                break;
            }
            else if (answer == "1")
            {
                journal._entries.Clear();
                Console.WriteLine("Journal Cleared");
                break;
            }
            else
            {
                Console.WriteLine("Invalid selection, select one of the listed options");
            }
        }
    }
    public void _quit()
    {
        while (true)
        {
            Console.WriteLine("Are you sure you want to quit?");
            Console.WriteLine("1. Yes");
            Console.WriteLine("2. No");

            string answer = Console.ReadLine();

            if (answer == "2")
            {
                break;
            }
            else if (answer == "1")
            {
                Console.WriteLine("Goodbye");
                Environment.Exit(0);
            }
            else
            {
                Console.WriteLine("Invalid selection, select one of the listed options");
            }
        }
    }
}