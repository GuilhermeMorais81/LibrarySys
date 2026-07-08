using System.Security.Cryptography;
using LibrarySys.Controller.InputHandlers;
using LibrarySys.Controller.Validation;
using LibrarySys.Models;
using LibrarySys.Repositories;
using LibrarySys.View;
using LibrarySys.View.Screens;
using LibrarySys.View.Screens.Input;

namespace LibrarySys.Controller.Services;

public class BookServices
{
    public static void Create()
    {
        try
        {
            var bookRepo = new BookRepository();
            var authorRepo = new AuthorRepository();

            var title = UniversalInputHandler.ReceiveString
            ("Enter the name of the book", "This name can not be used. Try again", 4, 160);
            var authorName = AuthorInputHandler.ReceiveRegisteredAuthorName
            ("Enter the name of the author (The author should be already registered on the system)");
            
            var authors = authorRepo.ReadByName(authorName);
            var authorChoosed = (int) UniversalInputHandler.ReceiveNumber
            (
                UIFormatter.GenerateAuthorListText(authors) + 
                "\nSelect one author by its index on the list", 
                "Index not found. Try again",
                1,
                (short)authors.Count
            );
            
            if(AuthorValidators.IsAuthorBookRepeated(authors[authorChoosed - 1].AuthorId, title))
            {
                InputDenialScreen.Load("This book was already added to the system");
            }
            else
            {
                var releaseYear = UniversalInputHandler.ReceiveNumber
                ("Enter the Release Year", "Invalid Release Year. Try again", 1450, (short)DateTime.Now.Year);
                var price = UniversalInputHandler.ReceiveNumber
                ("Enter the price of the book", "Invalid price. Try again", 0m, 1000m);
                
                
                var quantity = UniversalInputHandler.ReceiveNumber
                ("Enter the quantity of books", "This number can not be used. Try again", 1, 1000);
                var book = new Book(authors[authorChoosed - 1].AuthorId, Guid.NewGuid(), title, releaseYear, price);
                
                bookRepo.Create(book, quantity);
                SucessMessage.Load($"{title} was Sucessfully added.");
            }
        }
        catch(Exception e)
        {
            ErrorHandler.ShowError(e);
        }
    }

    public static void Read()
    {
        try
        {
            var book = BookInputHandler.ReceiveRegisteredBook();
            if (book == null) InputDenialScreen.Load("Book not found.");
            else SucessMessage.Load(UIFormatter.GenerateBookSummaryText(book));
        }
        catch(Exception e)
        {
            ErrorHandler.ShowError(e);
        }
    }

    public static void Delete()
    {
        try
        {
            var bookRepo = new BookRepository();
            var book = BookInputHandler.ReceiveRegisteredBook();
            if (book == null) InputDenialScreen.Load("Book not found.");
            else
            {
                bookRepo.DeleteWithBookInventory(new Book(book.AuthorId, book.BookId, null, null, null));
                SucessMessage.Load($"The book was successfully deleted");
            }
        }
        catch(Exception e)
        {
            ErrorHandler.ShowError(e);
        }
    }

    public static void Update()
    {
        try
        {
            var repo = new Repository<Book>();
            var authorRepo = new AuthorRepository();
            var BookAuthorDTO = BookInputHandler.ReceiveRegisteredBook();
            if(BookAuthorDTO == null) InputDenialScreen.Load("Book not found");
            else
            {
                var book = BookAuthorDTO.ToEntity();
                var newTitle = BookInputHandler.ReceiveUpdatedTitle();
                var newReleaseYear = BookInputHandler.ReceiveUpdatedReleaseYear();
                var newPrice = BookInputHandler.ReceiveUpdatedPrice();
                var authorName = BookInputHandler.ReceiveNewAuthorName();
                book.UpdateFields(newTitle, newReleaseYear, newPrice);

                if(authorName != null)
                {
                    var authors = authorRepo.ReadByName(authorName);
                    var authorChoosed = (int) UniversalInputHandler.ReceiveNumber
                    (
                        UIFormatter.GenerateAuthorListText(authors) + 
                        "\nSelect one author by its index on the list", 
                        "Index not found. Try again",
                        1,
                        (short)authors.Count
                    );
                    
                    if(AuthorValidators.IsAuthorBookRepeated(authors[authorChoosed - 1].AuthorId, newTitle!)) {
                        InputDenialScreen.Load("This author already have this book registered");
                        return;
                    }
                    book.AuthorId = authors[authorChoosed - 1].AuthorId;
                }
                repo.Update(book);
                SucessMessage.Load("The book was successfully updated.");
            }
        }
        catch(Exception e)
        {
            ErrorHandler.ShowError(e);
        }
    }

    public static void IncreaseQuantity()
    {
        try
        {
            var bookRepo = new BookRepository();
            var book = BookInputHandler.ReceiveRegisteredBook();
            if (book == null) InputDenialScreen.Load("Book not found.");
            else
            {
                var increase = 
                UniversalInputHandler.ReceiveNumber
                (
                    $"{UIFormatter.GenerateBookSummaryText(book)}\n\nEnter the increase of copies", 
                    "This number can not be used. Try again", 
                    1, 
                    10000
                );
                bookRepo.UpdateBookQuantity(book.BookId, increase);
                SucessMessage.Load("The quantity was successfully increased.");
            }
        }
        catch(Exception e)
        {
            ErrorHandler.ShowError(e);
        }
    }
}