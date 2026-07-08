using LibrarySys.Interfaces;

namespace LibrarySys.View.Screens.Navigation;

public class IndentificationScreen : IScreen
{
    public static void Load(string? text)
    {
        Console.Clear();
        Console.WriteLine($"Welcome:\n{UIFormatter.LINE}");
        Console.WriteLine(text);
    }
}