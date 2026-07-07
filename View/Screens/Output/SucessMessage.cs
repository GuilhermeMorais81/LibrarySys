using LibrarySys.Interfaces;

namespace LibrarySys.View.Screens;

public class SucessMessage : IScreen
{
    public static void Load(string? text)
    {
        Console.Clear();
        UIFormatter.PrintWithColor($"{text}\n{UIFormatter.LINE}", ConsoleColor.Green);
        UIUtilities.Pause();
    }
}