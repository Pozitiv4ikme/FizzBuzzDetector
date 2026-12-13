/// <summary>
/// Represents the result of FizzBuzz word replacement on an input string.
/// </summary>
/// <param name="Output">The transformed text with replaced words.</param>
/// <param name="NumberOfCoincidences">The total number of replaced words.</param>
public record FizzBuzzResult(string Output, int NumberOfCoincidences);