using Dapper.Contrib.Extensions;
using LibrarySys.Dtos;

namespace LibrarySys.Models;

[Table("[Book]")]
public class Book
{
    public Guid AuthorId { get; set; }
    [ExplicitKey]
    public Guid BookId { get; set; }
    public string? Title { get; set; }
    public short? ReleaseYear { get; set; }
    public decimal? Price { get; set; }

    public Book() {}

    public Book(Guid authorId, Guid id, string? title, short? releaseYear, decimal? price)
    {
        AuthorId = authorId;
        BookId = id;
        Title = title;
        ReleaseYear = releaseYear;
        Price = price;
    }

    public Book(ReadByBookAuthorDTO readByBookAuthorDTO)
    {
        AuthorId = readByBookAuthorDTO.AuthorId;
        BookId = readByBookAuthorDTO.BookId;
        Title = readByBookAuthorDTO.Title;
        ReleaseYear = readByBookAuthorDTO.ReleaseYear;
        Price = readByBookAuthorDTO.Price;
    }

    public void UpdateFields(string? newTitle, short? newReleaseYear, decimal? newPrice)
    {
        Title = newTitle ?? Title;
        //If is null, stays as it is
        ReleaseYear = newReleaseYear ?? ReleaseYear;
        Price = newPrice ?? Price;
    }
}