namespace LibrarySys.Controller.Validation;

public class UniversalValidators
{
    public static bool IsValidString(string input, byte minLength, byte maxLength)
    {
        if(string.IsNullOrWhiteSpace(input)) return false;
        return input.Length <= maxLength && input.Length >= minLength;
    }

    public static bool IsValidNumber(string input, decimal min, decimal max)
    {
        if (string.IsNullOrWhiteSpace(input)) return false;
        if (!decimal.TryParse(input, out decimal number)) return false;
        Console.WriteLine(number + "\n" + input);
        return number >= min && number <= max;
    }

    public static bool IsValidNumber(string input, short min, short max)
    {
        if (string.IsNullOrWhiteSpace(input)) return false;
        if (!short.TryParse(input, out short number)) return false;
        return number >= min && number <= max;
    }

    public static bool IsValidNumber(string input, byte min, byte max)
    {
        if (string.IsNullOrWhiteSpace(input)) return false;
        if (!byte.TryParse(input, out byte number)) return false;
        return number >= min && number <= max;
    }
}