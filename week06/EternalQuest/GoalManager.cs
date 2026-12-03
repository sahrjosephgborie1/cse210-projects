using System.IO; 
public class GoalManager
{
    private List<Goal> _goals;
    private int _score;
    public GoalManager()
    {
        _goals = new List<Goal>();
        _score = 0;
    }
    public void Start()
    {
        
    }
    public void DisplayPlayerInfo()
    {
        Console.WriteLine($"{_score}");
    }
    public void ListGoalNames()
    {
        Console.WriteLine("The types of Goals are: ");
        Console.WriteLine("     1. Simple Goal");
        Console.WriteLine("     2. Eternal Goal");
        Console.WriteLine("     3. Checklist Goal");

    }
    public void ListGoalDetails()
    {
        int count = 0;
        foreach (Goal goal in _goals)
        {
            count ++;
            Console.WriteLine("The goals are: ");
            Console.WriteLine($"{count}. {goal.GetDetailsString()}");
        }
    }
    public void CreateGoal()
    {
        ListGoalNames();
        Console.WriteLine("Which type of goal would you like to create? ");
        int userInput = int.Parse(Console.ReadLine());
        
        if (userInput == 1)
        {         
            // create Simple Goal   
            Console.WriteLine("What is the name of your Goal? ");
            string name = Console.ReadLine();

            Console.WriteLine("What is a short description of it? ");
            string description = Console.ReadLine();

            Console.WriteLine("What is the amount of points associated with this goal? ");
            string points = (Console.ReadLine());

            SimpleGoal simpleGoal1 = new SimpleGoal(name,description, points);

            // add points to score
            // int pointsInt = int.Parse(points);
            // _score = pointsInt;
            _goals.Add(simpleGoal1);

            
        }
        else if (userInput == 2)
        {
            // create Eternal Goal   
            Console.WriteLine("What is the name of your Goal? ");
            string name = Console.ReadLine();

            Console.WriteLine("What is a short description of it? ");
            string description = Console.ReadLine();

            Console.WriteLine("What is the amount of points associated with this goal? ");
            string points = (Console.ReadLine());

            EternalGoal eternalGoal1 = new EternalGoal(name, description, points);

            // add
            _goals.Add(eternalGoal1);
        } 
        else if (userInput == 3)
        {
            // create CheckList Goal   
            Console.Write("What is the name of your Goal? ");
            string name = Console.ReadLine();

            Console.Write("What is a short description of it? ");
            string description = Console.ReadLine();

            Console.Write("What is the amount of points associated with this goal? ");
            string points = (Console.ReadLine());

            Console.Write("How many times does this goal need to be accomplished for a bonus? ");
            int target = int.Parse(Console.ReadLine());

            Console.Write("What is the bonus for accomplishing it that many times? ");
            int bonus = int.Parse(Console.ReadLine());

            ChecklistGoal checklistGoal1 = new ChecklistGoal(name, description, points, target, bonus);

            // add
            _goals.Add(checklistGoal1);
        }
        else
        {
            Console.WriteLine("Invalid input!");
            return;
        } 
        
    }
    public void RecordEvent()
    {
        Console.WriteLine("The goals are: ");
        
        for (int i = 0; i < _goals.Count; i++)
        {
            foreach (Goal goal in _goals)
            {
                string goalname = goal.GetName();
                Console.WriteLine($"{i}. {goalname}");
            }
        }

        Console.WriteLine("Which goal did you accomplish? ");
        int UserInput = int.Parse(Console.ReadLine());

        for (int i = 0; i < _goals.Count; i++)
        {
            foreach (Goal goal in _goals)
            {
                string goalname = goal.GetName();
                if (UserInput == i)
                {
                    goal.RecordEvent();
                    string points = goal.GetPoints();
                    int pointInt = int.Parse(points);
                    pointInt += pointInt;
                    string newPoints = pointInt.ToString();
                    goal.SetPoint(newPoints);
                    goal.IsComplete();
                    Console.WriteLine($"Congratulations! You have earned  {newPoints} points!");
                    Console.WriteLine($"You now have {goal.GetPoints} points.");
                }
            }
        }

    }
    public void SaveGoals(string filename)
    {
        using (StreamWriter outputFile = new StreamWriter(filename))
        {
            foreach (Goal g in _goals)
            {
                int score = _score;
                outputFile.WriteLine($"{score}");
                outputFile.WriteLine($"{g.GetStringRepresentation()}");
            }
        }
    }
    public void LoadGoals(string filename)
    {
        string[] lines = System.IO.File.ReadAllLines(filename);

        foreach (string line in lines)
        {
            string[] parts = line.Split(",");
            // to be edited
            string firstName = parts[0];
            string lastName = parts[1];
        }
    }
}