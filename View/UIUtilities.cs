namespace LibrarySys.View;

public class UIUtilities
{
    public static void Pause()
    {
        UIFormatter.PrintWithColor("\nPress any key to continue: ", ConsoleColor.Gray);
        Console.ReadKey();
    }
}