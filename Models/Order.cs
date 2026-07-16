using System.Runtime.CompilerServices;
using Dapper.Contrib.Extensions;
using LibrarySys.Repositories;

namespace LibrarySys.Models;

[Table("[Order]")]
public class Order : IDisposable
{
    public Guid UserId { get; set; }
    [ExplicitKey]
    public Guid OrderId { get; set; }
    public decimal? TotalValue { get; set; } = 0;
    [Write(false)]
    public List<OrderItem> Items { get; set; } = new List<OrderItem>();

    public Order() {}

    public Order(Guid userId, Guid id)
    {
        OrderId = id;
        UserId = userId;
    }

    public bool Add(OrderItem receivedItem)
    {
        if(IsRepeatedBook(receivedItem.BookId)) return false;
        Items.Add(receivedItem);
        SetTotalValue();
        return true;
    }

    public bool Remove(int index)
    {
        if(IsEmpty()) return false;
        var bookRepo = new BookRepository();
        TotalValue -= Items[index].GetItemValue();
        bookRepo.UpdateBookQuantity(Items[index].BookId, (short)Items[index].Quantity!);
        Items.RemoveAt(index);
        return true;
    }

    public void SetTotalValue()
    {
        TotalValue = 0;
        foreach(var item in Items)
        {
            TotalValue += item.GetItemValue();
        }
    }

    public void Dispose()
    {
        var bookRepo = new BookRepository();
        if(!IsEmpty())
        {
            foreach(var item in Items)
            {
                bookRepo.UpdateBookQuantity(item.BookId, (short)item.Quantity!);
            }
        }
    }

    public bool IsEmpty()
    {
        return Items.Count == 0;
    }

    public bool IsRepeatedBook(Guid bookId)
    {
        return Items.Any(item => item.BookId == bookId);
    }
}