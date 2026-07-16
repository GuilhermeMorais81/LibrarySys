using LibrarySys.Controller.InputHandlers;
using LibrarySys.View;

namespace LibrarySys.Controller.Services;

public class AdminServices
{
    private static bool _ContinueApp = true;
    private static string[] _Options;

    static AdminServices()
    {
        _Options = [
            "Add Books", 
            "Search for a book", 
            "Update a book", 
            "Increase book Quantity", 
            "Delete a book", 
            "Add author", 
            "Exit"
        ];
    }

    public static void EndApp()
        =>_ContinueApp = false;
    

    public static void SelectServices()
    {
        while(_ContinueApp)
        {
            byte option = UniversalInputHandler.ReceiveNumber(
                UIFormatter.GenerateMenuText(_Options) + 
                "\nSelect one of the options above",
                "Incorrect option. Try again",
                1, 
                (byte)_Options.Length
            );
            switch(option)
            {
                case 1: 
                    BookServices.Create();
                break;
                case 2:
                    BookServices.Read();
                break;
                case 3:
                    BookServices.Update();
                break;
                case 4:
                    BookServices.IncreaseQuantity();
                break;
                case 5:
                    BookServices.Delete();
                break;
                case 6:
                    AuthorServices.Create();
                break;
                case 7:
                    EndApp();
                break;
            }
        }
    }
}