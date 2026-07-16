using System.Text;
using LibrarySys.Dtos;
using LibrarySys.Models;
using LibrarySys.Repositories;

namespace LibrarySys.View;

public class UIFormatter()
{
    public const string LINE = "--------------------------------------------";
    public static void PrintWithColor(string text, ConsoleColor color)
    {
        Console.ForegroundColor = color;
        Console.Write(text);
        Console.ResetColor();
    }

    public static string GenerateMenuText(string[] options)
    {
        int i = 1;
        var sb = new StringBuilder();
        sb.Append(LINE + "\n");
        foreach(string item in options)
        {
            sb.Append($"{i} - {item}\n");
            i++;
        }
        return sb.ToString();
    }

    public static string GenerateAuthorListText(List<Author> authors)
    {
        var sb = new StringBuilder();
        var i = 1;
        foreach(var author in authors)
        {
            sb.Append($"{i} - {author.ToString()} \n");
            i++;
        }
        return sb.ToString();
    }

    public static string GenerateBookSummaryText(ReadByBookAuthorDTO book)
    {
        var sb = new StringBuilder();
        sb.Append($"Book: {book.Title}\n\n");
        sb.Append($"- Author: {book.AuthorName}\n");
        sb.Append($"- Released in: {book.ReleaseYear}\n");
        sb.Append($"- On sale for {book.Price}\n");
        sb.Append($"- Avaiable copies: {book.Quantity}");
        return sb.ToString();
    }

    public static string GenerateOrderSummaryText(Order order)
    {
        if(order.IsEmpty()) throw new InvalidOperationException("You did not add any books to your order");
        var sb = new StringBuilder();
        var i = 1;
        foreach(var item in order.Items)
        {
            sb.Append($"{i} - {item.ToString()} \n");
            i++;
        }
        sb.Append("=> Order total price: " + order.TotalValue);
        return sb.ToString();
    }

}