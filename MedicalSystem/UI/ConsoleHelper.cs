using System.Globalization;

namespace MedicalSystem.UI;

internal static class ConsoleHelper
{
    
    public static int? ReadInt()
    {
        return int.TryParse(Console.ReadLine(), out var value) ? value : null;
    }

    public static DateTime? ReadDate(string format = "dd.MM.yyyy") =>
        ParseDate(Console.ReadLine(), format);


    public static DateTime? ParseDate(string? input, string format = "dd.MM.yyyy")
    {
        return DateTime.TryParseExact(input, format,
            CultureInfo.InvariantCulture,
            DateTimeStyles.None, out var value) ? value : null;
    }
}
