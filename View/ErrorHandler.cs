using System.Security.Cryptography.X509Certificates;
using LibrarySys.View.Screens;
using LibrarySys.View.Screens.Navigation;

namespace LibrarySys.View;

public class ErrorHandler
{
    public static void ShowError(Exception e)
    {
        Console.Clear();
        DefaultErrorScreen.Load(null);
        UIFormatter.PrintWithColor(e.Message + "\n", ConsoleColor.Red);
        UIFormatter.PrintWithColor(e.StackTrace + "\n", ConsoleColor.Red);
    } 

    
}