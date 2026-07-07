using Dapper;
using LibrarySys.Models;
using Microsoft.Data.SqlClient;

namespace LibrarySys.Repositories;

public class AuthorRepository
{
    private readonly SqlConnection _connection;
    public AuthorRepository() => 
        _connection = ConnectionFactory.GetConnection()!;

    public List<Author> ReadByName(string name)
    {
        var sql = "SELECT * FROM [Author] WHERE [Name] = @Name";
        return _connection.Query<Author>(sql, new { @Name = name }).ToList<Author>();
    }

    public IEnumerable<string> ListMagnumOpus()
    {
        var sql = "SELECT [MagnumOpus] FROM [Author]";
        return _connection.Query<string>(sql);
    }
}