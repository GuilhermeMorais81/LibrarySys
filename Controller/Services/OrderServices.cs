using System.Linq.Expressions;
using LibrarySys.Controller.InputHandlers;
using LibrarySys.Models;
using LibrarySys.Repositories;
using LibrarySys.View;
using LibrarySys.View.Screens;
using LibrarySys.View.Screens.Input;

namespace LibrarySys.Controller.Services;

public class OrderServices
{


    public static void AddItem(ref Order order)
    {
        try
        {
            var bookRepo = new BookRepository();
            var bookDto = BookInputHandler.ReceiveRegisteredBook();
            if(bookDto == null) InputDenialScreen.Load("Book not found");
            else
            {
                if(bookDto.Quantity == 0) InputDenialScreen.Load("Sorry, this book is sold out :(");
                else
                {
                    byte maxQuantity = (byte)(bookDto.Quantity <= 30 ? bookDto.Quantity : 30);
                    var quantity = UniversalInputHandler.ReceiveNumber
                    (
                        "How much copies you want to order", 
                        "This quantity can not be used. Try again", 
                        1, 
                        maxQuantity
                    );
                    var orderItem = new OrderItem(order.OrderId, bookDto.BookId, Guid.NewGuid(), quantity, bookDto.ToEntity());

                    if(order.Add(orderItem))
                    {
                        bookRepo.UpdateBookQuantity(bookDto.BookId, (short)-quantity);
                        SucessMessage.Load("The item was successfully added to your order.");
                    }
                    else InputDenialScreen.Load("This book was already added to your order");
                    
                }
                
            }
        }
        catch(Exception e)
        {
            ErrorHandler.ShowError(e);
        }
    }

    public static void RemoveItem(ref Order order)
    {
        try
        {
            var index = (int)UniversalInputHandler.ReceiveNumber
            (
                $"{UIFormatter.GenerateOrderSummaryText(order)}\n Select the item to remove by its number",
                "Invalid index. Try again",
                1,
                order.Items.Count
            );
            order.Remove(index - 1);
            SucessMessage.Load("The item was removed from your order.");
        }
        catch(InvalidOperationException e)
        {
            InputDenialScreen.Load(e.Message);
        }
        catch(Exception e)
        {
            ErrorHandler.ShowError(e);
        }
    }

    public static void Create(ref Order order)
    {
        try
        {
            var orderRepo = new OrderRepository();
            var confirm = (int)UniversalInputHandler.ReceiveNumber
            (
                $"{UIFormatter.GenerateOrderSummaryText(order)}\n Enter 1 to confirm your order or 0 to return to the menu",
                "Invalid option. Try again",
                0,
                1
            );
            
            if(confirm == 1)
            {
                orderRepo.CreateWithOrders(order);
                SucessMessage.Load("Your order was successfully saved.");
                order = new Order(order.UserId, Guid.NewGuid());
            }
        }
        catch(InvalidOperationException e)
        {
            InputDenialScreen.Load(e.Message);
        }
        catch(Exception e)
        {
            ErrorHandler.ShowError(e);
        }
    }

    public static void View(ref Order order)
    {
        try 
        {
            SucessMessage.Load(UIFormatter.GenerateOrderSummaryText(order));
        }
        catch(InvalidOperationException e)
        {
            InputDenialScreen.Load(e.Message);
        }
    }
}