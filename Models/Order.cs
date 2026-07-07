using Dapper.Contrib.Extensions;

namespace LibrarySys.Models;

[Table("[Order]")]
public class Order
{
    public Guid UserId { get; set; }
    [ExplicitKey]
    public Guid OrderId { get; set; }
    public decimal? TotalValue { get; set; }
    [Write(false)]
    public List<OrderItem> Items { get; set; } = new List<OrderItem>();

    public Order() {}

    public Order(Guid userId, Guid id, List<OrderItem> items)
    {
        OrderId = id;
        UserId = userId;
        Items = items;
        SetTotalValue();
    }

    public void SetTotalValue()
    {
        TotalValue = 0;
        foreach(var item in Items)
        {
            TotalValue += item.GetItemValue();
        }
    }
}