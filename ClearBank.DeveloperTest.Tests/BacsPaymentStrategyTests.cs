using FluentAssertions;

namespace ClearBank.DeveloperTest.Tests;

using Concrete;

public class BacsPaymentStrategyTests
{
    [Fact]
    public void IsPaymentValid_Should_Return_False_When_Account_Is_Null()
    {
        // Arrange
        var bacsStrategy = new BacsPaymentStrategy();
        var paymentRequest = new MakePaymentRequest();

        // Act
        var result = bacsStrategy.IsPaymentValid(null, paymentRequest);

        // Assert
        result.Should().BeFalse();
    }

    [Fact]
    public void IsPaymentValid_Should_Return_False_When_AllowedPaymentSchemes_Does_Not_Contain_Bacs()
    {
        // Arrange
        var bacsStrategy = new BacsPaymentStrategy();
        var account = new Account { AllowedPaymentSchemes = AllowedPaymentSchemes.FasterPayments };
        var paymentRequest = new MakePaymentRequest();

        // Act
        var result = bacsStrategy.IsPaymentValid(account, paymentRequest);

        // Assert
        result.Should().BeFalse();
    }

    [Fact]
    public void IsPaymentValid_Should_Return_True_When_AllowedPaymentSchemes_Contains_Bacs()
    {
        // Arrange
        var bacsStrategy = new BacsPaymentStrategy();
        var account = new Account { AllowedPaymentSchemes = AllowedPaymentSchemes.Bacs };
        var paymentRequest = new MakePaymentRequest();

        // Act
        var result = bacsStrategy.IsPaymentValid(account, paymentRequest);

        // Assert
        result.Should().BeTrue();
    }
}
