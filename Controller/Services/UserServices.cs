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
    private static Order? _UserOrder;
    private static bool _ContinueApp = true;
    private static string[] _Options;

    static UserServices()
    {
        _Options = [
           "Search for a book",
           "Add a book to your order",
           "See your actual order",
           "Remove an item from your order",
           "Finish order",
           "Exit"
        ];
    }

    public static void IndentifyUser()
    {
        IndentificationScreen.Load(null);
        byte selected = UniversalInputHandler.ReceiveNumber
        (
            "Select 1 to Sign in if you already have an account or 2 to sign up if you do not have one",
            "This option does not exist. try again",
            1,
            2
        );
        if(selected == 1) SignIn();
        else SignUp();
    }

    public static void SignUp()
    {
        try
        {
            var name = UniversalInputHandler.ReceiveString("Enter your name:", "You can not use this name. Try again", 6, 160);
            var email = UserInputHandler.ReceiveUniqueEmail("Enter your Email");
            var password = UniversalInputHandler.ReceiveString
            ("Enter a password (min characters: 16)", "You can not use this password. Try again", 16, 160);

            _User = new User
            (Guid.NewGuid(), name, BCrypt.Net.BCrypt.HashPassword(password), email, false);

            var userRepo = new Repository<User>();
            userRepo.Create(_User);
            SucessMessage.Load("Your account was successfully registered");
            SelectServices();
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
                if((bool)_User.IsAdmin!) AdminServices.SelectServices();
                else SelectServices();
            }
            else InputDenialScreen.Load("Attempts Exceed...");
        }
        catch(Exception e)
        {
            ErrorHandler.ShowError(e);
        }
    }

    public static void SelectServices()
    {
        _UserOrder = new Order(_User!.UserId, Guid.NewGuid());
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
                    BookServices.Read();
                break;
                case 2:
                    OrderServices.AddItem(ref _UserOrder!);
                break;
                case 3:
                    OrderServices.View(ref _UserOrder!);
                break;
                case 4:
                    OrderServices.RemoveItem(ref _UserOrder!);
                break;
                case 5:
                    OrderServices.Create(ref _UserOrder!);
                break;
                case 6:
                    EndApp();
                break;
            }
        }
    }

    public static void EndApp()
    {
        if(_UserOrder != null) _UserOrder.Dispose();
        _ContinueApp = false;
    }
}