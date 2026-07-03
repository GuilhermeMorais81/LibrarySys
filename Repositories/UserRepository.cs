using Dapper;
using Dapper.Contrib.Extensions;
using LibrarySys.Models;
using Microsoft.Data.SqlClient;

namespace LibrarySys.Repositories;

public class UserRepository : Repository<User>
{
    private readonly SqlConnection _connection;
    public UserRepository() => 
        _connection = ConnectionFactory.GetConnection()!;

    public User ReadByEmail(string email)
    {
        var sql = "SELECT * FROM [User] WHERE [Email] = @Email";
        return _connection.QueryFirstOrDefault<User>(sql, new { @Email = email })!;
    }
}