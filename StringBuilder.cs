using System;
using System.Text;
using System.Text.RegularExpressions;

class Program
{
    static void Main()
    {
        //stringbuilder
        StringBuilder sb = new StringBuilder();
        sb.Append("Modern ");
        sb.Append("Milkman");
        Console.WriteLine(sb.ToString());

        //regular expression
        string email = "kavya@example.com";
        bool isValid = Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$");
        Console.WriteLine(isValid);
        // extract digits
        string input = "Milk123Mint456";
MatchCollection matches = Regex.Matches(input, @"\d+");

foreach (Match match in matches)
{
    Console.WriteLine(match.Value); // 123, 456
}
    }
}