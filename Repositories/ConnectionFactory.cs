using LibrarySys.View;
using System.Text.Json;
using Microsoft.Data.SqlClient;

namespace LibrarySys.Repositories;
public class ConnectionFactory
{
    private static readonly string _ConnString;

    static ConnectionFactory() {
       try
        {
            string filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "appsettings.Development.json");
            if(!File.Exists(filePath)) throw new FileNotFoundException("app sentings not found");
            string rawText = File.ReadAllText(filePath);
            using JsonDocument json = JsonDocument.Parse(rawText);
            _ConnString = json.RootElement
                .GetProperty("ConnectionStrings")
                .GetProperty("SqlDatabase")
                .GetString()!
                ?? throw new NullReferenceException("connString not found");
        } 
        catch(Exception e)
        {
            ErrorHandler.ShowError(e);
            throw;
        }
    }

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