using LibrarySys.Repositories;
using LibrarySys.View.Screens.Input;

namespace LibrarySys.Controller.Validation;

public class UserValidators
{
    public static bool IsValidEmail(string input)
    {
        if(!UniversalValidators.IsValidString(input, 5, 160)) return false;
        return input.Any(c => c == '@') && input.Any(c => c == '.');
    }
    public static bool IsEmailAlreadyRegistered(string email)
    {
        var userRepo = new UserRepository();
        var user = userRepo.ReadByEmail(email);
        return user != null;
    }

    public static bool VerifyPassword(string hash)
    {
        byte attempts = 1;
        while(attempts <= 5)
        {
            AskInputScreen.Load("Enter your password:");
            string input = Console.ReadLine()!;
            if(UniversalValidators.IsValidString(input, 16, 160) && BCrypt.Net.BCrypt.Verify(input, hash))
            {
                return true;
            }
            else {
                InputDenialScreen.Load($"Incorred password. Try again");
                attempts++;
            }
        }
        return false;
    }
}