using LibrarySys.Controller.Validation;
using LibrarySys.Dtos;
using LibrarySys.Repositories;
using LibrarySys.View.Screens.Input;

namespace LibrarySys.Controller.InputHandlers;
public class BookInputHandler
{
    public static string? ReceiveUpdatedTitle()
    {
        while(true)
        {
            AskInputScreen.Load("Enter the new title or enter 0 to leave this info as it is");
            string input = Console.ReadLine()!;
            if(input == "0") return null;
            if(UniversalValidators.IsValidString(input, 4, 160)) return input;
            else InputDenialScreen.Load("This title can not be used. Try again");
        }
    } 

    public static short? ReceiveUpdatedReleaseYear()
    {
        while(true)
        {
            AskInputScreen.Load("Enter the new Release Year or enter 0 to leave this info as it is");
            string input = Console.ReadLine()!;
            if(input == "0") return null;
            if(UniversalValidators.IsValidNumber(input, 1450, (short)DateTime.Now.Year)) return short.Parse(input);
            else InputDenialScreen.Load("This year can not be used. Try again");
        }
    } 

    public static decimal? ReceiveUpdatedPrice()
    {
        while(true)
        {
            AskInputScreen.Load("Enter the new price or enter 0 to leave this info as it is");
            string input = Console.ReadLine()!;
            if(input == "0") return null;
            if(UniversalValidators.IsValidNumber(input, 0m, 1000)) return decimal.Parse(input);
            else InputDenialScreen.Load("This price can not be used. Try again");
        }
    }

    public static string? ReceiveNewAuthorName()
    {
        while(true)
        {
            AskInputScreen.Load("If you want to change the author, enter 1. If you want to leave as it is, enter 0");
            if(Console.ReadLine()! == "0") return null;
            return AuthorInputHandler.ReceiveRegisteredAuthorName("Enter the new Author name");
        }
    }

    public static ReadByBookAuthorDTO ReceiveRegisteredBook()
    {
        var bookRepo = new BookRepository();
        var title = UniversalInputHandler.ReceiveString
        ("Enter the name of the book", "This name can not be used. Try again", 4, 160);
        var authorName = AuthorInputHandler.ReceiveRegisteredAuthorName
            ("Enter the name of the author (The author should be already registered on the system)");
        return bookRepo.ReadByTitleAndAuthor(title, authorName);
    }
}