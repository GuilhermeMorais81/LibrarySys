using LibrarySys.Interfaces;

namespace LibrarySys.View.Screens.Navigation;

public class AdminMenuScreen : IScreen
{
    public static void Load(string? text)
    {
        string[] services = 
        {"Add Books", "Search for a book", "Update an book", "Increase book Quantity", "Delete a book", "Exit"};
        Console.Clear();
        Console.WriteLine($"Welcome\n{UIFormatter.LINE}");
        Console.WriteLine(UIFormatter.GenerateMenuText(services));
        Console.WriteLine("Choose one of the options:");
    }
}