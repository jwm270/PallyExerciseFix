using System.Linq;

namespace PalindromeExercise;

public class WordSmith
{

    public bool IsAPalindrome(string? input)
    {
        if (input is null) return false;
      
        var cleaned = new string(input.Where(char.IsLetterOrDigit)
            .Select(char.ToLowerInvariant)
            .ToArray());

        int i = 0, j = cleaned.Length - 1;
        while (i < j)
        {
            if (cleaned[i] != cleaned[j]) return false;
            i++; j--;
        }
        return true;
    }
}