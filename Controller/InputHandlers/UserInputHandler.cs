using LibrarySys.Controller.Validation;
using LibrarySys.Models;
using LibrarySys.View.Screens.Input;

namespace LibrarySys.Controller.InputHandlers;

public class UserInputHandler
{
    public static string ReceiveUniqueEmail(string message)
    {
        while(true)
        {
            AskInputScreen.Load(message);
            string input = Console.ReadLine()!;
            if(UserValidators.IsValidEmail(input))
            {
                if(!UserValidators.IsEmailAlreadyRegistered(input)) 
                    return input.Trim().ToLower();
                else InputDenialScreen.Load("This email is already registered. Try another one");
            }
            else InputDenialScreen.Load("This email is invalid. Try again");
        }
    }

    public static string ReceiveRegisteredEmail(string message)
    {
        while(true)
        {
           AskInputScreen.Load(message);
           string input = Console.ReadLine()!;
           if(UserValidators.IsValidEmail(input))
            {
                if(UserValidators.IsEmailAlreadyRegistered(input)) 
                    return input.Trim().ToLower();
                else InputDenialScreen.Load("Email not found. Try again");
            }
            else InputDenialScreen.Load("This email is invalid. Try again");
        }
    }
}