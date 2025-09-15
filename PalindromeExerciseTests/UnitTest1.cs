using Xunit;
using PalindromeExercise;

namespace PalindromeExerciseTests
{
    public class UnitTest1
    {
        [Theory]
        
        [InlineData("racecar", true)]
        [InlineData("abba", true)]
        [InlineData("abcba", true)]
        [InlineData("ab", false)]
        [InlineData("hello", false)]
        
        [InlineData("RaceCar", true)]
        [InlineData("Noon", true)]
        
        [InlineData("A man, a plan, a canal: Panama!", true)]
        [InlineData("No 'x' in Nixon", true)]
        [InlineData("Was it a car or a cat I saw?", true)]
        
        [InlineData("", true)]      
        [InlineData("a", true)]     
        [InlineData(null, false)]   
        public void IsAPalindrome(string? input, bool expected)
        {
            // Arrange
            var smith = new WordSmith();

            // Act
            var actual = smith.IsAPalindrome(input);

            // Assert
            Assert.Equal(expected, actual);
        }
    }
}