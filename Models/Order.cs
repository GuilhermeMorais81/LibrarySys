using Dapper.Contrib.Extensions;

namespace LibrarySys.Models;

[Table("[Order]")]
public class Order : Base
{
    public Guid UserId { get; set; }
    public decimal? TotalValue { get; set; }
    [Write(false)]
    public List<OrderItem> Items { get; set; } = new List<OrderItem>();

    public Order() {}

    public Order(Guid userId, decimal? totalValue, List<OrderItem> items)
    {
        UserId = userId;
        TotalValue = totalValue;
        Items = items;
    }

    public void SetTotalValue()
    {
        foreach(var item in Items)
        {
            TotalValue += item.getItemValue();
        }
    }
}