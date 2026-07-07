using System.Security.Cryptography.X509Certificates;
using LibrarySys.Interfaces;

namespace LibrarySys.View.Screens.Navigation;

public class DefaultErrorScreen : IScreen
{
    public static void Load(string? text)
    {
        Console.Clear();
        UIFormatter.PrintWithColor($"Error\n{UIFormatter.LINE}\n", ConsoleColor.Red);
        Console.WriteLine("Something went wrong, Please try again later.");
        UIUtilities.Pause();
    }
}