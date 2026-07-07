using LibrarySys.Controller.Validation;
using LibrarySys.Models;
using LibrarySys.View.Screens.Input;

namespace LibrarySys.Controller.InputHandlers;

public class AuthorInputHandler
{
    public static string ReceiveRegisteredAuthorName(string message) 
    {
        while(true)
        {
            AskInputScreen.Load(message);
            string input = Console.ReadLine()!;
            if(UniversalValidators.IsValidString(input, 5, 160))
            {
                if(AuthorValidators.IsAuthorNameRegistered(input)) return input;
                else InputDenialScreen.Load("Author not found. Try again");
            }
            else InputDenialScreen.Load("Incorrect Author name entered.Try again");
        }
    }
}