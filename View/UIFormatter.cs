using System.Text;

namespace LibrarySys.View;

public class UIFormatter()
{
    public const string LINE = "--------------------";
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
        foreach(string item in options)
            sb.Append($"{i} - {item}\n");
        return sb.ToString();
    }


}