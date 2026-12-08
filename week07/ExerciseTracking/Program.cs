using System;

class Program
{
    static void Main(string[] args)
    {
        List<Activity> activities = new List<Activity>();
        // objects
        Running running1 = new Running("03 Nov 2022",30,3.0);
        Cycling cycling1 = new Cycling("8 Dec 2026", 40, 30);
        Swimming swimming1 = new Swimming("8 Dec 2026", 60, 10);

        // Add activity to list
        activities.Add(running1);
        activities.Add(cycling1);
        activities.Add(swimming1);

        foreach (Activity action in activities)
        {
            Console.WriteLine(action.GetSummary());
        }
    }
}

