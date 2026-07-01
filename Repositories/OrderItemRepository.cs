using LibrarySys.Models;
using Microsoft.Data.SqlClient;

namespace LibrarySys.Repositories;

public class OrderItemRepository : Repository<OrderItem>
{
    private readonly SqlConnection _connection;
    public OrderItemRepository() => 
        _connection = ConnectionFactory.GetConnection()!;

}