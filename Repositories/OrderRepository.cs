using LibrarySys.Models;
using Microsoft.Data.SqlClient;

namespace LibrarySys.Repositories;

public class OrderRepository : Repository<Order>
{
    private readonly SqlConnection _connection;
    public OrderRepository() => 
        _connection = ConnectionFactory.GetConnection()!;

    public void CreateWithOrders(Order order)
    {
        if(order.TotalValue == null) throw new NullReferenceException("Total value is null");
        var orderItemRepo = new Repository<OrderItem>();
        Create(order);
        foreach(OrderItem item in order.Items) {
            orderItemRepo.Create(item);
        }
    }
}