using LibrarySys.Models;

namespace LibrarySys.Dtos;

public class ReadByBookAuthorDTO
{
    public Guid AuthorId { get; set; }
    public Guid BookId { get; set; }
    public required string AuthorName { get; set; }
    public required string Title { get; set; }
    public short ReleaseYear { get; set; }
    public decimal Price { get; set; }
    public short Quantity { get; set; }

    public Book ToEntity()
    {
        return new Book
        (
            AuthorId,
            BookId,
            Title,
            ReleaseYear,
            Price
        );
    }
}