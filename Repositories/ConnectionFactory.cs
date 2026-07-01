using System.ComponentModel;
using LibrarySys.View;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace LibrarySys.Repositories;
public class ConnectionFactory
{
    private static IConfiguration _configuration;
    private static readonly string _ConnString = _configuration.GetConnectionString("SqlDatabase")!;

    public static SqlConnection? GetConnection()
    {
        try
        {
            return new SqlConnection(_ConnString);
        }
        catch(Exception e)
        {
            ErrorHandler.ShowError(e);
            return null;
        }
    }
}