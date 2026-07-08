using LibrarySys.Controller.InputHandlers;
using LibrarySys.Controller.Validation;
using LibrarySys.Models;
using LibrarySys.Repositories;
using LibrarySys.View;
using LibrarySys.View.Screens;
using LibrarySys.View.Screens.Input;
using LibrarySys.View.Screens.Navigation;

namespace LibrarySys.Controller.Services;

public class UserServices
{
    private static User? _User;
    private static bool _ContinueApp = true;
    
    private static string[] _Options;

    static UserServices()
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

    public static void IndentifyUser()
    {
        IndentificationScreen.Load(null);
        byte selected = UniversalInputHandler.ReceiveNumber
        (
            "Select 1 to Sign in if you already have an account or 0 to sign up if you do not have one",
            "This option does not exist. try again",
            1,
            2
        );
        if(selected == 1) SignIn();
        else SignUp();
    }

    public static void SignUp()
    {
        var name = UniversalInputHandler.ReceiveString("Enter your name:", "You can not use this name. Try again", 6, 160);
        var email = UserInputHandler.ReceiveUniqueEmail("Enter your Email");
        var password = UniversalInputHandler.ReceiveString
        (
            "Enter a password (min characters: 16)", 
            "You can not use this password. Try again",
            16,
            160
        );
        _User = new User
        (
            Guid.NewGuid(),
            name,
            BCrypt.Net.BCrypt.HashPassword(password),
            email,
            false
        );
        try
        {
            var userRepo = new Repository<User>();
            userRepo.Create(_User);
            SucessMessage.Load("Your account was successfully registered");
        }
        catch(Exception e)
        {
            ErrorHandler.ShowError(e);
        }
    }

    public static void SignIn()
    {
        try
        {
            var userRepo = new UserRepository();
            var email = UserInputHandler.ReceiveRegisteredEmail("Enter your email");
            var foundUser = userRepo.ReadByEmail(email) ?? throw new NullReferenceException("Null user Received");
            if (UserValidators.VerifyPassword(foundUser.PasswordHash!))
            {
                _User = foundUser;
                SucessMessage.Load($"Welcome {_User!.Name}");
                if((bool)_User.IsAdmin!) SelectAdminServices();
                else SelectUserServices();
            }
            else InputDenialScreen.Load("Attempts Exceed...");
        }
        catch(Exception e)
        {
            ErrorHandler.ShowError(e);
        }
    }

    public static void EndApp()
        =>_ContinueApp = false;
    

    public static void SelectAdminServices()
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

    public static void SelectUserServices()
    {
        
    }
}