using System;

class Program
{
    static void Main(string[] args)
    {
        // Exceeding Requirements:
    // 1. Added an animated loading spinner with a timed delay when saving and loading goal files.
    // 2. Replaced standard comma delimiters with a custom pipe ('|') delimiter in file, so users can include commas in goal names and descriptions without breaking file loading.
    // 3. Added input validation to gracefully handle invalid menu and goal-type choices.


        GoalManager manager = new GoalManager();
        manager.Start();
    }

}