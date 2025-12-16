using Domain.Enums;

namespace Domain.Tests.Enums;

public class PaymentMethodTypeTests
{
    [Fact]
    public void PaymentMethodType_HasExpectedValues()
    {
        // Arrange & Act
        var values = Enum.GetValues<PaymentMethodType>();

        // Assert
        Assert.Contains(PaymentMethodType.CreditCard, values);
        Assert.Contains(PaymentMethodType.DebitCard, values);
        Assert.Equal(2, values.Length);
    }

    [Theory]
    [InlineData(PaymentMethodType.CreditCard, 0)]
    [InlineData(PaymentMethodType.DebitCard, 1)]
    public void PaymentMethodType_HasCorrectNumericValues(PaymentMethodType paymentMethodType, int expectedValue)
    {
        // Assert
        Assert.Equal(expectedValue, (int)paymentMethodType);
    }

    [Fact]
    public void PaymentMethodType_CanBeConvertedToString()
    {
        // Arrange
        var paymentMethodType = PaymentMethodType.CreditCard;

        // Act
        var result = paymentMethodType.ToString();

        // Assert
        Assert.Equal("CreditCard", result);
    }

    [Fact]
    public void PaymentMethodType_CanBeParsedFromString()
    {
        // Arrange
        var paymentMethodTypeString = "DebitCard";

        // Act
        var result = Enum.Parse<PaymentMethodType>(paymentMethodTypeString);

        // Assert
        Assert.Equal(PaymentMethodType.DebitCard, result);
    }
}
