using System.Runtime.InteropServices;
using System.Security.Cryptography.X509Certificates;
using LibrarySys.Controller.InputHandlers;
using LibrarySys.Models;
using LibrarySys.Repositories;
using LibrarySys.View;
using LibrarySys.View.Screens;

namespace LibrarySys.Controller.Services;

public class AuthorServices
{
    public static void Create()
    {
        try
        {
            var repo = new Repository<Author>();
            var name = 
            UniversalInputHandler.ReceiveString("Enter the author's name", "This name can not be used. Try again", 5, 160);
            var country = 
            UniversalInputHandler.ReceiveString("Enter the birth country of the author", "Invalid country name. Try again", 3, 160);
            var magnumOpus = 
            UniversalInputHandler.ReceiveString
            ("Enter the magnum opus of this author (most famous work)", "Invalid magnum opus. Try again", 4, 160);
            repo.Create(new Author(Guid.NewGuid(), name, country, magnumOpus));
            SucessMessage.Load($"{name} was successfully registered.");
        }
        catch(Exception e)
        {
            ErrorHandler.ShowError(e);
        }
    }
}