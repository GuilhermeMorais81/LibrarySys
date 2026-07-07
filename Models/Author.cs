using System.Reflection;
using Dapper.Contrib.Extensions;

namespace LibrarySys.Models;

[Table("[Author]")]
public class Author
{
    [ExplicitKey]
    public Guid AuthorId { get; set; }
    public string? Name { get; set; }
    public string? Country { get; set; }

    public string? MagnumOpus { get; set; }

    public Author() {}

    public Author(Guid id, string name, string country, string magnumOpus)
    {
        AuthorId = id;
        Name = name;
        Country = country;
        MagnumOpus = magnumOpus;
    }

    public override string ToString()
    {
        return $"{Name} | Author from {MagnumOpus} | Country: {Country}";
    }
}