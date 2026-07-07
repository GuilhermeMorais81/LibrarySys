using LibrarySys.Interfaces;

namespace LibrarySys.View.Screens.Input;

public class InputDenialScreen : IScreen
{
    public static void Load(string? text)
    {
        Console.Clear();
        UIFormatter.PrintWithColor($"{text}\n{UIFormatter.LINE}\n", ConsoleColor.Red);
        UIUtilities.Pause();
    }
}