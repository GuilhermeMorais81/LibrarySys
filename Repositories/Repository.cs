using Dapper.Contrib.Extensions;
using Microsoft.Data.SqlClient;

namespace LibrarySys.Repositories;

public class Repository<T> where T : class
{
    private readonly SqlConnection _connection;
    public Repository() => 
        _connection = ConnectionFactory.GetConnection()!;


    public void Create(T model)
        => _connection.Insert<T>(model);
    
    public T Read(Guid id)
        => _connection.Get<T>(id);
    
    public List<T> GetAll()
        => _connection.GetAll<T>().ToList<T>();
    
    public void Update(T model)
        => _connection.Update<T>(model);
    
    public void Delete(T model)
        => _connection.Delete<T>(model);
}