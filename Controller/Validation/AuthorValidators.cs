using LibrarySys.Models;
using LibrarySys.Repositories;

namespace LibrarySys.Controller.Validation;

public class AuthorValidators
{
    public static bool IsAuthorNameRegistered(string name)
    {
        var authorRepo = new AuthorRepository();
        var authors = authorRepo.ReadByName(name);
        return authors.Count != 0;
    }

    public static bool IsAuthorBookRepeated(Guid authorId, string title)
    {
        var bookRepo = new BookRepository();
        var authorBooks = bookRepo.GetAuthorBooksTitle(authorId);
        return authorBooks.Any(bookTitle => bookTitle.Equals(title, StringComparison.OrdinalIgnoreCase));
    }
}