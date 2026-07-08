using LibrarySys.Controller.Validation;
using LibrarySys.View.Screens.Input;

namespace LibrarySys.Controller.InputHandlers;

public class UniversalInputHandler
{
    public static string ReceiveString(string message, string denialMessage, byte minLen, byte maxLen)
    {
        while(true)
        {
            AskInputScreen.Load(message);
            string input = Console.ReadLine()!;
            if(UniversalValidators.IsValidString(input, minLen, maxLen)) return input.Trim();
            else InputDenialScreen.Load(denialMessage);
        }
    }

    public static short ReceiveNumber(string message, string denialMessage, short min, short max)
    {
        while(true)
        {
            AskInputScreen.Load(message);
            string input = Console.ReadLine()!;
            if(UniversalValidators.IsValidNumber(input, min, max)) return short.Parse(input);
            else InputDenialScreen.Load(denialMessage);
        }
    }

    public static byte ReceiveNumber(string message, string denialMessage, byte min, byte max)
    {
        while(true)
        {
            AskInputScreen.Load(message);
            string input = Console.ReadLine()!;
            if(UniversalValidators.IsValidNumber(input, min, max)) return byte.Parse(input);
            else InputDenialScreen.Load(denialMessage);
        }
    }

    public static byte ReceiveNumber(string denialMessage, byte min, byte max)
    {
        while(true)
        {
            string input = Console.ReadLine()!;
            if(UniversalValidators.IsValidNumber(input, min, max)) return byte.Parse(input);
            else InputDenialScreen.Load(denialMessage);
        }
    }

    public static decimal ReceiveNumber(string message, string denialMessage, decimal min, decimal max)
    {
        while(true)
        {
            AskInputScreen.Load(message);
            string input = Console.ReadLine()!;
            if(UniversalValidators.IsValidNumber(input, min, max)) return decimal.Parse(input);
            else InputDenialScreen.Load(denialMessage);
        }
    }
}