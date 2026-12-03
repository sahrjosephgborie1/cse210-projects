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
        // Console.WriteLine($"You have {_score} points.");
        // Console.WriteLine();
        // Console.WriteLine("Menu Options:");
        // Console.WriteLine("     1. Create New Goal");
        // Console.WriteLine("     2. List Goals");
        // Console.WriteLine("     3. Save Goals");
        // Console.WriteLine("     4. Load Goals");
        // Console.WriteLine("     5. Record Event");
        // Console.WriteLine("     6. Quit");
        // Console.WriteLine("Select a choice from the menu: ");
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
                outputFile.WriteLine($"{g.GetDetailsString()}");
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