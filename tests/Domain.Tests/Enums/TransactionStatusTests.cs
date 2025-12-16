using Domain.Enums;

namespace Domain.Tests.Enums;

public class TransactionStatusTests
{
    [Fact]
    public void TransactionStatus_HasExpectedValues()
    {
        // Arrange & Act
        var values = Enum.GetValues<TransactionStatus>();

        // Assert
        Assert.Contains(TransactionStatus.Pending, values);
        Assert.Contains(TransactionStatus.Processing, values);
        Assert.Contains(TransactionStatus.Succeeded, values);
        Assert.Contains(TransactionStatus.Failed, values);
        Assert.Equal(4, values.Length);
    }

    [Theory]
    [InlineData(TransactionStatus.Pending, 0)]
    [InlineData(TransactionStatus.Processing, 1)]
    [InlineData(TransactionStatus.Succeeded, 2)]
    [InlineData(TransactionStatus.Failed, 3)]
    public void TransactionStatus_HasCorrectNumericValues(TransactionStatus status, int expectedValue)
    {
        // Assert
        Assert.Equal(expectedValue, (int)status);
    }

    [Fact]
    public void TransactionStatus_CanBeConvertedToString()
    {
        // Arrange
        var status = TransactionStatus.Succeeded;

        // Act
        var result = status.ToString();

        // Assert
        Assert.Equal("Succeeded", result);
    }

    [Fact]
    public void TransactionStatus_CanBeParsedFromString()
    {
        // Arrange
        var statusString = "Succeeded";

        // Act
        var result = Enum.Parse<TransactionStatus>(statusString);

        // Assert
        Assert.Equal(TransactionStatus.Succeeded, result);
    }
}
