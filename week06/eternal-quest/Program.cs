using System;
using System.Collections.Generic;
using System.IO;

abstract class Goal
{
    protected string _name;
    protected string _description;
    protected int _points;
    protected bool _isComplete;

    public string Name => _name;
    public string Description => _description;
    public int Points => _points;
    public bool IsCompleteFlag => _isComplete;

    public Goal(string name, string description, int points)
    {
        _name = name;
        _description = description;
        _points = points;
        _isComplete = false;
    }

    public abstract int RecordEvent();

    public virtual bool IsComplete()
    {
        return _isComplete;
    }

    public virtual string GetStatus()
    {
        return _isComplete ? "[X]" : "[ ]";
    }
}

class SimpleGoal : Goal
{
    public SimpleGoal(string name, string description, int points)
        : base(name, description, points)
    {
    }

    public override int RecordEvent()
    {
        if (!_isComplete)
        {
            _isComplete = true;
            return _points;
        }
        return 0;
    }
}

class EternalGoal : Goal
{
    public EternalGoal(string name, string description, int points)
        : base(name, description, points)
    {
    }

    public override int RecordEvent()
    {
        // Eternal goals never complete
        return _points;
    }

    public override bool IsComplete()
    {
        return false;
    }
}

class ChecklistGoal : Goal
{
    protected int _targetCount;
    protected int _bonus;
    protected int _timesCompleted;

    public int TargetCount => _targetCount;
    public int Bonus => _bonus;
    public int TimesCompleted => _timesCompleted;

    public ChecklistGoal(string name, string description, int points, int targetCount, int bonus)
        : base(name, description, points)
    {
        _targetCount = targetCount;
        _bonus = bonus;
        _timesCompleted = 0;
    }

    public override int RecordEvent()
    {
        if (_timesCompleted < _targetCount)
        {
            _timesCompleted++;
            int totalPoints = _points;
            if (_timesCompleted == _targetCount)
            {
                _isComplete = true;
                totalPoints += _bonus;
            }
            return totalPoints;
        }
        return 0;
    }

    public override bool IsComplete()
    {
        return _timesCompleted >= _targetCount;
    }

    public override string GetStatus()
    {
        return $"[{(_isComplete ? "X" : " ")}] Completed {_timesCompleted}/{_targetCount} times";
    }
}

class Program
{
    static List<Goal> goals = new List<Goal>();
    static int totalScore = 0;

    static void Main(string[] args)
    {
        bool quit = false;

        while (!quit)
        {
            Console.WriteLine($"\nYou have {totalScore} points.\n");
            Console.WriteLine("Menu Options:");
            Console.WriteLine(" 1. Create New Goal");
            Console.WriteLine(" 2. List Goals");
            Console.WriteLine(" 3. Save Goals");
            Console.WriteLine(" 4. Load Goals");
            Console.WriteLine(" 5. Record Event");
            Console.WriteLine(" 6. Quit");
            Console.Write("Select a choice from the menu: ");
            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    CreateNewGoal();
                    break;
                case "2":
                    ListGoals();
                    break;
                case "3":
                    SaveGoals();
                    break;
                case "4":
                    LoadGoals();
                    break;
                case "5":
                    RecordEvent();
                    break;
                case "6":
                    quit = true;
                    break;
                default:
                    Console.WriteLine("Invalid choice, try again.");
                    break;
            }
        }
    }

    static void CreateNewGoal()
    {
        Console.WriteLine("\nThe types of Goals are:");
        Console.WriteLine(" 1. Simple Goal");
        Console.WriteLine(" 2. Eternal Goal");
        Console.WriteLine(" 3. Checklist Goal");
        Console.Write("Which type of goal would you like to create? ");
        string typeChoice = Console.ReadLine();

        Console.Write("Enter the goal name: ");
        string name = Console.ReadLine();

        Console.Write("Enter the goal description: ");
        string description = Console.ReadLine();

        Console.Write("Enter the points for this goal: ");
        int points = int.Parse(Console.ReadLine());

        switch (typeChoice)
        {
            case "1":
                goals.Add(new SimpleGoal(name, description, points));
                break;
            case "2":
                goals.Add(new EternalGoal(name, description, points));
                break;
            case "3":
                Console.Write("Enter the target count for this checklist goal: ");
                int targetCount = int.Parse(Console.ReadLine());
                Console.Write("Enter the bonus points for completing the checklist: ");
                int bonus = int.Parse(Console.ReadLine());
                goals.Add(new ChecklistGoal(name, description, points, targetCount, bonus));
                break;
            default:
                Console.WriteLine("Invalid goal type.");
                break;
        }
    }

    static void ListGoals()
    {
        Console.WriteLine("\nYour Goals:");
        for (int i = 0; i < goals.Count; i++)
        {
            Goal g = goals[i];
            Console.WriteLine($"{i + 1}. {g.GetStatus()} {g.Name} ({g.Description})");
        }
    }

    static void SaveGoals()
    {
        Console.Write("Enter filename to save goals: ");
        string filename = Console.ReadLine();

        using (StreamWriter writer = new StreamWriter(filename))
        {
            writer.WriteLine(totalScore);
            foreach (Goal g in goals)
            {
                if (g is SimpleGoal)
                {
                    writer.WriteLine("SimpleGoal");
                    writer.WriteLine(g.Name);
                    writer.WriteLine(g.Description);
                    writer.WriteLine(g.Points);
                    writer.WriteLine(g.IsCompleteFlag);
                }
                else if (g is EternalGoal)
                {
                    writer.WriteLine("EternalGoal");
                    writer.WriteLine(g.Name);
                    writer.WriteLine(g.Description);
                    writer.WriteLine(g.Points);
                }
                else if (g is ChecklistGoal checklistGoal)
                {
                    writer.WriteLine("ChecklistGoal");
                    writer.WriteLine(checklistGoal.Name);
                    writer.WriteLine(checklistGoal.Description);
                    writer.WriteLine(checklistGoal.Points);
                    writer.WriteLine(checklistGoal.TargetCount);
                    writer.WriteLine(checklistGoal.Bonus);
                    writer.WriteLine(checklistGoal.TimesCompleted);
                }
            }
        }
        Console.WriteLine("Goals saved successfully.");
    }

    static void LoadGoals()
    {
        Console.Write("Enter filename to load goals: ");
        string filename = Console.ReadLine();

        if (!File.Exists(filename))
        {
            Console.WriteLine("File not found.");
            return;
        }

        goals.Clear();

        string[] lines = File.ReadAllLines(filename);
        int index = 0;
        totalScore = int.Parse(lines[index++]);

        while (index < lines.Length)
        {
            string type = lines[index++];
            switch (type)
            {
                case "SimpleGoal":
                    {
                        string name = lines[index++];
                        string description = lines[index++];
                        int points = int.Parse(lines[index++]);
                        bool isComplete = bool.Parse(lines[index++]);
                        SimpleGoal g = new SimpleGoal(name, description, points);
                        if (isComplete) g.RecordEvent();  // mark complete
                        goals.Add(g);
                    }
                    break;

                case "EternalGoal":
                    {
                        string name = lines[index++];
                        string description = lines[index++];
                        int points = int.Parse(lines[index++]);
                        EternalGoal g = new EternalGoal(name, description, points);
                        goals.Add(g);
                    }
                    break;

                case "ChecklistGoal":
                    {
                        string name = lines[index++];
                        string description = lines[index++];
                        int points = int.Parse(lines[index++]);
                        int targetCount = int.Parse(lines[index++]);
                        int bonus = int.Parse(lines[index++]);
                        int timesCompleted = int.Parse(lines[index++]);
                        ChecklistGoal g = new ChecklistGoal(name, description, points, targetCount, bonus);
                        for (int i = 0; i < timesCompleted; i++)
                        {
                            g.RecordEvent();
                        }
                        goals.Add(g);
                    }
                    break;

                default:
                    Console.WriteLine("Unknown goal type found in file.");
                    break;
            }
        }
        Console.WriteLine("Goals loaded successfully.");
    }

    static void RecordEvent()
    {
        Console.WriteLine("\nWhich goal did you accomplish?");
        for (int i = 0; i < goals.Count; i++)
        {
            Goal g = goals[i];
            Console.WriteLine($"{i + 1}. {g.Name}");
        }
        Console.Write("Enter the number of the goal: ");
        int choice = int.Parse(Console.ReadLine());
        if (choice < 1 || choice > goals.Count)
        {
            Console.WriteLine("Invalid choice.");
            return;
        }
        Goal selectedGoal = goals[choice - 1];
        int pointsEarned = selectedGoal.RecordEvent();
        totalScore += pointsEarned;
        Console.WriteLine($"You earned {pointsEarned} points!");
    }
}
