using LibrarySys.Interfaces;

namespace LibrarySys.View.Screens.Navigation;

public class IndentificationScreen : IScreen
{
    public static void Load(string? text)
    {
        Console.Clear();
        Console.WriteLine($"Welcome:\n{UIFormatter.LINE}");
        Console.WriteLine("Select one of the options below");
        Console.WriteLine("1 - Sign in\t2 - Sign up");
    }
}