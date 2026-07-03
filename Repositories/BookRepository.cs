using Dapper;
using LibrarySys.Dtos;
using LibrarySys.Models;
using Microsoft.Data.SqlClient;
using Microsoft.IdentityModel.Tokens.Experimental;

namespace LibrarySys.Repositories;

public class BookRepository : Repository<Book>
{
    private readonly SqlConnection _connection;
    public BookRepository() => 
        _connection = ConnectionFactory.GetConnection()!;
    
    public void CreateWithNewAuthor(Book book, Author author, short quantity)
    {
        var authorRepo = new Repository<Author>();
        var inventoryRepo = new Repository<BookInventory>();
        var bookInventory = new BookInventory(Guid.NewGuid(), book.BookId, quantity);
        authorRepo.Create(author);
        Create(book);
        inventoryRepo.Create(bookInventory);
    } 

    public void Create(Book book, short quantity)
    {
        var inventoryRepo = new Repository<BookInventory>();
        var bookInventory = new BookInventory(Guid.NewGuid(), book.BookId, quantity);
        Create(book);
        inventoryRepo.Create(bookInventory);
    }

    public void DeleteWithBookInventory(Book book)
    {
        string sql = "DELETE FROM [BookInventory] WHERE [BookId] = @Id";
        _connection.Execute(sql, new { Id = book.BookId});
        Delete(book);
    }

    public ReadByBookAuthorDTO ReadByTitleAndAuthor(string title, string authorName)
    {
        string sql = @"
            SELECT 
                * 
            FROM 
                [vw_books_author_inventory] 
            WHERE [Title] = @Title AND [AuthorName] = @Name
        ";
        return _connection.QueryFirstOrDefault<ReadByBookAuthorDTO>(sql, new { @Title = title, @Name = authorName })!;
    }
}