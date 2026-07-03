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
    private static User? User;

    public static void IndentifyUser()
    {
        IndentificationScreen.Load(null);
        byte selected = UniversalInputHandler.ReceiveNumber
        (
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
        User = new User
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
            userRepo.Create(User);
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
                User = foundUser;
                SucessMessage.Load($"Welcome {User.Name}");
            }
            else InputDenialScreen.Load("Attempts Exceed...");
        }
        catch(Exception e)
        {
            ErrorHandler.ShowError(e);
        }
    }
}