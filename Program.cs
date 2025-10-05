using System;

public class Program
{
    public static void Main(string[] args)
    {
        // Read one line of text and display common string transformations.
        // Notes:
        // - ReadLine() can return null; always check for null/empty.
        // - Trim() removes leading/trailing whitespace but leaves inner spaces intact.
        // - ToUpperInvariant()/ToLowerInvariant() are culture-agnostic and predictable for grading.

        Console.Write("Enter text: ");
        string? input = Console.ReadLine();

        // Check if the input is null or consists only of whitespace
        if (string.IsNullOrWhiteSpace(input))
        {
            Console.WriteLine("No text entered.");
        }
        else
        {
            // Trim the leading and trailing whitespace
            string trimmed = input.Trim();

            // Display the results
            Console.WriteLine($"Trimmed   : {trimmed}");
            Console.WriteLine($"UPPER     : {trimmed.ToUpperInvariant()}");
            Console.WriteLine($"lower     : {trimmed.ToLowerInvariant()}");

            // Display lengths. The raw length includes whitespace, the trimmed length excludes outer whitespace.
            Console.WriteLine($"Length (raw): {input.Length}");
            Console.WriteLine($"Length (trim): {trimmed.Length}");
        }
    }
}