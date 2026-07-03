using LibrarySys.Interfaces;

namespace LibrarySys.View.Screens.Input;

public class AskInputScreen : IScreen
{
    public static void Load(string? text)
    {
        Console.Clear();
        Console.WriteLine($"{text}:\n{UIFormatter.LINE}");
    }
}