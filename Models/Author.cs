using Dapper.Contrib.Extensions;

namespace LibrarySys.Models;

[Table("[Author]")]
public class Author
{
    [ExplicitKey]
    public Guid AuthorId { get; set; }
    public string? Name { get; set; }
    public string? Country { get; set; }

    [Write(false)]
    public List<Book> Books { get; set; } = new List<Book>();

    public Author() {}

    public Author(Guid id, string name, string country, List<Book> books)
    {
        AuthorId = id;
        Name = name;
        Country = country;
        Books = books;
    }

    public Author(Guid id, string name, string country)
    {
        AuthorId = id;
        Name = name;
        Country = country;
    }
}