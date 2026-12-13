using System.Text;

/// <summary>
/// Replaces every third and fifth word with its FizzBuzz label.
/// </summary>
public class FizzBuzzDetector
{
    /// <summary>
    /// Transforms the words in a string of 7 to 100 characters and counts the replacements.
    /// </summary>
    public FizzBuzzResult getOverlappings(string input)
    {   
        // checking if input string is null (cannot be)
        ArgumentNullException.ThrowIfNull(input);
        
        // checking if input is in needed range of characters 
        if (input.Length < 7 || input.Length > 100)
        {
            throw new ArgumentOutOfRangeException(nameof(input), "The lenght of input sting must be between " +
                                                                 "7 and 100 characters");
        }
        
        var output = new StringBuilder(input.Length);
        int numberOfCoincidences = 0;
        int index = 0;
        int wordNumber = 0;

        while (index < input.Length)
        {
            // copy all besides letter or number to output - we need to ignore space, commas or other stuff
            if (!char.IsLetterOrDigit(input[index]))
            {
                output.Append(input[index]);
                index++;
                continue;
            }

            int wordStart = index;
            index++;

            while (index < input.Length && IsWordCharacter(input, index))
            {
                index++;
            }

            wordNumber++;
            string? replacement = null;

            if (wordNumber % 15 == 0)
            {
                replacement = "FizzBuzz";
            }
            else if (wordNumber % 3 == 0)
            {
                replacement = "Fizz";
            }
            else if (wordNumber % 5 == 0)
            {
                replacement = "Buzz";
            }

            if (replacement is null)
            {
                output.Append(input, wordStart, index - wordStart);
            }
            else
            {
                output.Append(replacement);
                numberOfCoincidences++;
            }
        }
        
        return new FizzBuzzResult(output.ToString(), numberOfCoincidences);
    }
    
    /// <summary>
    /// Determines whether the character at the specified index belongs to a word,
    /// including internal apostrophes in contractions.
    /// </summary>
    /// <returns><c>true</c> if the character is part of a word; otherwise, <c>false</c>.</returns>
    private static bool IsWordCharacter(string text, int index)
    {
        char current = text[index];

        if (char.IsLetterOrDigit(current))
        {
            return true;
        }

        if (current == '\'' || current == '’')
        {
            return index + 1 < text.Length && char.IsLetterOrDigit(text[index + 1]);
        }

        return false;
    }
}