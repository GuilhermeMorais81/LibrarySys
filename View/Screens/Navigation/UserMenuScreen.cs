using LibrarySys.Interfaces;

namespace LibrarySys.View.Screens.Navigation;

public class UserMenuScreen : IScreen
{
    public static void Load(string? text)
    {
        string[] services = {"Make new Order", "Search for a Book", "Exit"};
        Console.Clear();
        Console.WriteLine($"Welcome\n{UIFormatter.LINE}");
        Console.WriteLine(UIFormatter.GenerateMenuText(services));
    }
}