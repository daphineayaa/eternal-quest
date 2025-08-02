using System;
using System.Collections.Generic;
using System.IO;

abstract class Goal
{
    protected string _name;
    protected string _description;
    protected int _points;
    protected bool _isComplete;

    public Goal(string name, string description, int points)
    {
        _name = name;
        _description = description;
        _points = points;
        _isComplete = false;
    }

    public abstract void RecordEvent();

    public virtual string GetDetailsString()
    {
        string status = _isComplete ? "[X]" : "[ ]";
        return $"{status} {_name} ({_description})";
    }

    public bool IsComplete()
    {
        return _isComplete;
    }

    public int GetPoints()
    {
        return _points;
    }
}

class SimpleGoal : Goal
{
    public SimpleGoal(string name, string description, int points) : base(name, description, points) { }

    public override void RecordEvent()
    {
        if (!_isComplete)
        {
            _isComplete = true;
            Console.WriteLine($"You earned {_points} points!");
        }
        else
        {
            Console.WriteLine("This goal is already complete.");
        }
    }
}

class EternalGoal : Goal
{
    public EternalGoal(string name, string description, int points) : base(name, description, points) { }

    public override void RecordEvent()
    {
        Console.WriteLine($"You earned {_points} points!");
        // Eternal goals never complete
    }
}

class ChecklistGoal : Goal
{
    private int _targetCount;
    private int _currentCount;
    private int _bonus;

    public ChecklistGoal(string name, string description, int points, int targetCount, int bonus)
        : base(name, description, points)
    {
        _targetCount = targetCount;
        _bonus = bonus;
        _currentCount = 0;
    }

    public override void RecordEvent()
    {
        if (!_isComplete)
        {
            _currentCount++;
            Console.WriteLine($"You earned {_points} points!");

            if (_currentCount >= _targetCount)
            {
                _isComplete = true;
                Console.WriteLine($"Congrats! You completed the checklist goal and earned a bonus of {_bonus} points!");
            }
        }
        else
        {
            Console.WriteLine("This goal is already complete.");
        }
    }

    public override string GetDetailsString()
    {
        string status = _isComplete ? "[X]" : "[ ]";
        return $"{status} {_name} ({_description}) -- Completed {_currentCount}/{_targetCount} times";
    }
}

class GoalManager
{
    private List<Goal> _goals = new List<Goal>();
    private int _score = 0;

    public void AddGoal(Goal goal)
    {
        _goals.Add(goal);
    }

    public void DisplayGoals()
    {
        Console.WriteLine("\nYour Goals:");
        for (int i = 0; i < _goals.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {_goals[i].GetDetailsString()}");
        }
    }

    public void RecordGoalEvent(int index)
    {
        if (index < 0 || index >= _goals.Count)
        {
            Console.WriteLine("Invalid goal number.");
            return;
        }

        Goal goal = _goals[index];
        int beforeScore = _score;

        goal.RecordEvent();

        if (goal is ChecklistGoal checklistGoal)
        {
            // Add points plus bonus if completed
            if (checklistGoal.IsComplete())
            {
                _score += checklistGoal.GetPoints() + checklistGoal._bonus;
            }
            else
            {
                _score += checklistGoal.GetPoints();
            }
        }
        else if (!goal.IsComplete() || goal is EternalGoal)
        {
            _score += goal.GetPoints();
        }

        int pointsEarned = _score - beforeScore;
        if (pointsEarned > 0)
        {
            Console.WriteLine($"Total points earned this event: {pointsEarned}");
        }
        Console.WriteLine($"Total score: {_score}");
    }

    public void ShowScore()
    {
        Console.WriteLine($"\nYour current score is: {_score}");
    }

    public void Save(string filename)
    {
        using (StreamWriter writer = new StreamWriter(filename))
        {
            writer.WriteLine(_score);
            foreach (Goal goal in _goals)
            {
                if (goal is SimpleGoal)
                {
                    writer.WriteLine($"SimpleGoal|{goal._name}|{goal._description}|{goal._points}|{goal.IsComplete()}");
                }
                else if (goal is EternalGoal)
                {
                    writer.WriteLine($"EternalGoal|{goal._name}|{goal._description}|{goal._points}");
                }
                else if (goal is ChecklistGoal checklist)
                {
                    writer.WriteLine($"ChecklistGoal|{checklist._name}|{checklist._description}|{checklist._points}|{checklist._targetCount}|{checklist._bonus}|{checklist._currentCount}|{checklist.IsComplete()}");
                }
            }
        }
        Console.WriteLine("Goals and score saved.");
    }

    public void Load(string filename)
    {
        if (!File.Exists(filename))
        {
            Console.WriteLine("Save file not found.");
            return;
        }

        _goals.Clear();

        string[] lines = File.ReadAllLines(filename);
        _score = int.Parse(lines[0]);

        for (int i = 1; i < lines.Length; i++)
        {
            string[] parts = lines[i].Split('|');
            string type = parts[0];
            if (type == "SimpleGoal")
            {
                SimpleGoal sg = new SimpleGoal(parts[1], parts[2], int.Parse(parts[3]));
                if (bool.Parse(parts[4]))
                    sg.RecordEvent();  // Mark as complete
                _goals.Add(sg);
            }
            else if (type == "EternalGoal")
            {
                EternalGoal eg = new EternalGoal(parts[1], parts[2], int.Parse(parts[3]));
                _goals.Add(eg);
            }
            else if (type == "ChecklistGoal")
            {
                ChecklistGoal cg = new ChecklistGoal(parts[1], parts[2], int.Parse(parts[3]), int.Parse(parts[4]), int.Parse(parts[5]));
                for (int j = 0; j < int.Parse(parts[6]); j++)
                {
                    cg.RecordEvent();
                }
                _goals.Add(cg);
            }
        }
        Console.WriteLine("Goals and score loaded.");
    }
}

class Program
{
    static void Main(string[] args)
    {
        GoalManager goalManager = new GoalManager();

        bool quit = false;
        while (!quit)
        {
            Console.WriteLine("\nMenu Options:");
            Console.WriteLine("1. Create New Goal");
            Console.WriteLine("2. List Goals");
            Console.WriteLine("3. Save Goals");
            Console.WriteLine("4. Load Goals");
            Console.WriteLine("5. Record Event");
            Console.WriteLine("6. Show Score");
            Console.WriteLine("7. Quit");

            Console.Write("Select a choice from the menu: ");
            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    CreateGoal(goalManager);
                    break;
                case "2":
                    goalManager.DisplayGoals();
                    break;
                case "3":
                    Console.Write("Enter filename to save: ");
                    string saveFile = Console.ReadLine();
                    goalManager.Save(saveFile);
                    break;
                case "4":
                    Console.Write("Enter filename to load: ");
                    string loadFile = Console.ReadLine();
                    goalManager.Load(loadFile);
                    break;
                case "5":
                    goalManager.DisplayGoals();
                    Console.Write("Enter the goal number to record an event: ");
                    if (int.TryParse(Console.ReadLine(), out int goalNum))
                    {
                        goalManager.RecordGoalEvent(goalNum - 1);
                    }
                    else
                    {
                        Console.WriteLine("Invalid input.");
                    }
                    break;
                case "6":
                    goalManager.ShowScore();
                    break;
                case "7":
                    quit = true;
                    break;
                default:
                    Console.WriteLine("Invalid choice.");
                    break;
            }
        }
        Console.WriteLine("Thanks for using Eternal Quest!");
    }

    static void CreateGoal(GoalManager manager)
    {
        Console.WriteLine("\nTypes of Goals:");
        Console.WriteLine("1. Simple Goal");
        Console.WriteLine("2. Eternal Goal");
        Console.WriteLine("3. Checklist Goal");

        Console.Write("Select a goal type: ");
        string goalType = Console.ReadLine();

        Console.Write("Enter the name of the goal: ");
        string name = Console.ReadLine();

        Console.Write("Enter a short description: ");
        string description = Console.ReadLine();

        Console.Write("Enter points for this goal: ");
        int points = int.Parse(Console.ReadLine());

        switch (goalType)
        {
            case "1":
                manager.AddGoal(new SimpleGoal(name, description, points));
                break;
            case "2":
                manager.AddGoal(new EternalGoal(name, description, points));
                break;
            case "3":
                Console.Write("Enter the number of times to complete this goal: ");
                int targetCount = int.Parse(Console.ReadLine());
                Console.Write("Enter bonus points for completing this goal: ");
                int bonus = int.Parse(Console.ReadLine());
                manager.AddGoal(new ChecklistGoal(name, description, points, targetCount, bonus));
                break;
            default:
                Console.WriteLine("Invalid goal type.");
                break;
        }
    }
}
