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
        while (true)
        {
            Console.WriteLine($"You have {_score} points.");
            Console.WriteLine();
            Console.WriteLine("Menu Options:");
            Console.WriteLine("     1. Create New Goal");
            Console.WriteLine("     2. List Goals");
            Console.WriteLine("     3. Save Goals");
            Console.WriteLine("     4. Load Goals");
            Console.WriteLine("     5. Record Event");
            Console.WriteLine("     6. Quit");
            Console.Write("Select a choice from the menu: ");

            int userchoice = int.Parse(Console.ReadLine());

            if (userchoice == 6)
            {
                Console.WriteLine("Goodbye!");
                break;
            }
            else if (userchoice == 1)
            {
                CreateGoal();
                continue;
            }
            else if (userchoice == 2)
            {
                ListGoalDetails();
                continue;
            }
            else if (userchoice == 3)
            {
                Console.Write("What is the filename for the goal file? (end with .txt or .csv) ");
                string filename = Console.ReadLine();
                SaveGoals(filename);
                continue;
            }
            else if (userchoice == 4)
            {
                Console.Write("What is the filename for the goal file? (end with .txt or .csv) ");
                string filename = Console.ReadLine();
                LoadGoals(filename);
                continue;
            }
            else if (userchoice == 5)
            {
                RecordEvent();
                continue;
            }
            else
            {
                Console.WriteLine("Invalid input!");
                continue;
            }
        }
    }
    public void DisplayPlayerInfo()
    {
        Console.WriteLine($"{_score}");
    }
    public void ListGoalNames()
    {
        for (int i = 0; i < _goals.Count; i++)
        {
              
            Console.WriteLine($"{i + 1}. {_goals[i].GetName()}");
         
        }

    }
    public void ListGoalDetails()
    {
        Console.WriteLine("The goals are: ");
        int count = 0;
        foreach (Goal goal in _goals)
        {
            count ++;
  
            Console.WriteLine($"{count}. {goal.GetDetailsString()}");
        }
        Console.WriteLine();
    }
    public void CreateGoal()
    {
        Console.WriteLine("The types of Goals are: ");
        Console.WriteLine("     1. Simple Goal");
        Console.WriteLine("     2. Eternal Goal");
        Console.WriteLine("     3. Checklist Goal");

        
        Console.Write("Which type of goal would you like to create? ");
        int userInput = int.Parse(Console.ReadLine());
        
        if (userInput == 1)
        {         
            // create Simple Goal   
            Console.Write("What is the name of your Goal? ");
            string name = Console.ReadLine();

            Console.Write("What is a short description of it? ");
            string description = Console.ReadLine();

            Console.Write("What is the amount of points associated with this goal? ");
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
            Console.Write("What is the name of your Goal? ");
            string name = Console.ReadLine();

            Console.Write("What is a short description of it? ");
            string description = Console.ReadLine();

            Console.Write("What is the amount of points associated with this goal? ");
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
        ListGoalNames();
        Console.Write("Which goal did you accomplish? ");
        int UserInput = int.Parse(Console.ReadLine());

        Goal goalSelected = _goals[UserInput - 1];

        goalSelected.RecordEvent();
        int newPointEarned = int.Parse(goalSelected.GetPoints());

        if (goalSelected is ChecklistGoal checklistGoal && checklistGoal.IsComplete())
        {
            newPointEarned += checklistGoal.GetBonus();
        }

        _score += newPointEarned;

        Console.WriteLine($"Congratulations! You have earned  {newPointEarned} points!");
        Console.WriteLine($"You now have {_score} points.");
        Console.WriteLine();
    }
    public void SaveGoals(string filename)
    {
        Console.WriteLine("Saving File...");
        List<string> animationStrings = new List<string>();
        animationStrings.Add("|");
        animationStrings.Add("/");
        animationStrings.Add("-");
        animationStrings.Add("\\");
        animationStrings.Add("|");
        animationStrings.Add("/");
        animationStrings.Add("-");
        animationStrings.Add("\\");

        DateTime startTime = DateTime.Now;
        DateTime endTime = startTime.AddSeconds(5);

        int i = 0;

        while (DateTime.Now < endTime)
        {

            string s = animationStrings[i];
            Console.Write(s);
            Thread.Sleep(250);
            Console.Write("\b \b");

            i++;

            if (i >= animationStrings.Count)
            {
                i = 0;
            }
        }
        Console.WriteLine();

        using (StreamWriter outputFile = new StreamWriter(filename))
        {
            int score = _score;
            outputFile.WriteLine($"{score}");
            foreach (Goal g in _goals)
            {
                outputFile.WriteLine($"{g.GetStringRepresentation()}");
            }
        }
        Console.WriteLine("Done!");
    }
    public void LoadGoals(string filename)
    {
 
        string[] lines = System.IO.File.ReadAllLines(filename);

        Console.WriteLine("Loading File...");
        List<string> animationStrings = new List<string>();
        animationStrings.Add("|");
        animationStrings.Add("/");
        animationStrings.Add("-");
        animationStrings.Add("\\");
        animationStrings.Add("|");
        animationStrings.Add("/");
        animationStrings.Add("-");
        animationStrings.Add("\\");

        DateTime startTime = DateTime.Now;
        DateTime endTime = startTime.AddSeconds(5);

        int x = 0;

        while (DateTime.Now < endTime)
        {

            string s = animationStrings[x];
            Console.Write(s);
            Thread.Sleep(250);
            Console.Write("\b \b");

            x++;

            if (x >= animationStrings.Count)
            {
                x = 0;
            }
        }
        Console.WriteLine();

        _goals.Clear(); 
        _score = int.Parse(lines[0]);

        // Start at index 1 to read each saved goal line
        for (int i = 1; i < lines.Length; i++)
        {
            string[] parts = lines[i].Split(":", 2);
            string goalType = parts[0];
            string[] details = parts[1].Split("|");

            string name = details[0];
            string description = details[1];
            string points = details[2];

            if (goalType == "SimpleGoal")
            {
                SimpleGoal simpleGoal = new SimpleGoal(name, description, points);
                bool isComplete = bool.Parse(details[3]);
                if (isComplete)
                {
                    simpleGoal.RecordEvent(); // Restores _isComplete = true
                }
                _goals.Add(simpleGoal);
            }
            else if (goalType == "EternalGoal")
            {
                EternalGoal eternalGoal = new EternalGoal(name, description, points);
                _goals.Add(eternalGoal);
            }
            else if (goalType == "ChecklistGoal")
            {
                int bonus = int.Parse(details[3]);
                int target = int.Parse(details[4]);
                int amountCompleted = int.Parse(details[5]);

                ChecklistGoal checklistGoal = new ChecklistGoal(name, description, points, target, bonus);
                checklistGoal.SetAmountCompleted(amountCompleted);
                _goals.Add(checklistGoal);
            }
        }

        Console.WriteLine("Done!");
    }
}