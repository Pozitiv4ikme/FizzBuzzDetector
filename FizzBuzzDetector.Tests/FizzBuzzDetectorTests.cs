/// <summary>
/// Tests word replacement, formatting, and input validation.
/// </summary>
public class FizzBuzzDetectorTests
{
    /// <summary>
    /// Checks the full four-line rhyme and its nine replacements.
    /// </summary>
    [Fact]
    public void ShouldReplaceWordsInSampleText()
    {
        // Arrange
        var detector = new FizzBuzzDetector();
        const string input = "Mary had a little lamb\n" +
                             "Little lamb, little lamb\n" +
                             "Mary had a little lamb\n" +
                             "It's fleece was white as snow";
        const string expected = "Mary had Fizz little Buzz\n" +
                                "Fizz lamb, little Fizz\n" +
                                "Buzz had Fizz little lamb\n" +
                                "FizzBuzz fleece was Fizz as Buzz";
        
        // Act
        FizzBuzzResult result = detector.getOverlappings(input);
        
        // Assert
        Assert.Equal(expected, result.Output);
        Assert.Equal(9, result.NumberOfCoincidences);
    }

    /// <summary>
    /// Checks that both inclusive length limits are accepted.
    /// </summary>
    [Theory]
    [InlineData(7)]
    [InlineData(100)]
    public void ShouldAcceptBoundaryLengths(int lenght)
    {   
        // Arrange
        var detector = new FizzBuzzDetector();
        string input = new  string('a', lenght);
        
        // Act
        FizzBuzzResult result = detector.getOverlappings(input);
        
        // Assert
        Assert.Equal(input, result.Output);
        Assert.Equal(0, result.NumberOfCoincidences);
    }
    
    /// <summary>
    /// Checks that null input throws the expected exception.
    /// </summary>
    [Fact]
    public void ShouldThrownWhenInputIsNull()
    {
        var detector = new FizzBuzzDetector();
        
        Assert.Throws<ArgumentNullException>(() => detector.getOverlappings(null!));
    }
    
    /// <summary>
    /// Checks that lengths just outside the allowed range are rejected.
    /// </summary>
    [Theory]
    [InlineData(6)]
    [InlineData(101)]
    public void ShouldThrownWhenLengthIsInvalid(int lenght)
    {   
        var detector = new FizzBuzzDetector();
        string input = new  string('a', lenght);
        
        Assert.Throws<ArgumentOutOfRangeException>(() => detector.getOverlappings(input));
    }

    /// <summary>
    /// Checks that symbols and whitespace are copied unchanged.
    /// </summary>
    [Fact]
    public void ShouldKeepSymbolsAndWhitespaceUnchanged()
    {
        // Arrange
        var detector = new FizzBuzzDetector();
        const string input = " \t!? --\r\n";

        // Act
        FizzBuzzResult result = detector.getOverlappings(input);

        // Assert
        Assert.Equal(input, result.Output);
        Assert.Equal(0, result.NumberOfCoincidences);
    }
    
    /// <summary>
    /// Checks that straight and curly apostrophes can join a contraction.
    /// </summary>
    [Theory]
    [InlineData("One two It's.")]
    [InlineData("One two It’s.")]
    public void ShouldReplaceWordWithApostrophe(string input)
    {
        // Arrange
        var detector = new FizzBuzzDetector();

        // Act
        FizzBuzzResult result = detector.getOverlappings(input);

        // Assert
        Assert.Equal("One two Fizz.", result.Output);
        Assert.Equal(1, result.NumberOfCoincidences);
    }
    
    /// <summary>
    /// Checks that the fifteenth word contributes one replacement.
    /// </summary>
    [Fact]
    public void ShouldCountFizzBuzzAsOne()
    {
        // Arrange
        var detector = new FizzBuzzDetector();
        const string input = "a b c d e f g h i j k l m n o";
        const string expected = "a b Fizz d Buzz Fizz g h Fizz Buzz k Fizz m n FizzBuzz";

        // Act
        FizzBuzzResult result = detector.getOverlappings(input);

        // Assert
        Assert.Equal(expected, result.Output);
        Assert.Equal(7, result.NumberOfCoincidences);
    }
}