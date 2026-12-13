using System.Text;

public class FizzBuzzDetector
{
    public FizzBuzzResult getOverlappings(string input)
    {   
        // checking if input string is null (cannot be)
        ArgumentNullException.ThrowIfNull(input);

        if (input.Length < 7 || input.Length > 100)
        {
            throw new ArgumentOutOfRangeException(nameof(input), "The lenght of input sting must be between " +
                                                                 "7 and 100 characters");
        }
        
        var output = new StringBuilder(input.Length);
        int numberOfCoincidences = 0;
        
        return new FizzBuzzResult(output.ToString(), numberOfCoincidences);
    }
}