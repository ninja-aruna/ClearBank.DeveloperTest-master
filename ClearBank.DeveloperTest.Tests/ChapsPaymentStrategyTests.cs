using ClearBank.DeveloperTest.Concrete;
using FluentAssertions;

namespace ClearBank.DeveloperTest.Tests;

public class ChapsPaymentStrategyTests
{
    [Fact]
    public void IsPaymentValid_AccountIsNull_ReturnsFalse()
    {
        // Arrange
        var chapsPaymentStrategy = new ChapsPaymentStrategy();
        var makePaymentRequest = new MakePaymentRequest();

        // Act
        var result = chapsPaymentStrategy.IsPaymentValid(null, makePaymentRequest);

        // Assert
        result.Should().BeFalse();
    }

    [Fact]
    public void IsPaymentValid_Account_AllowedPaymentSchemes_Does_Not_Contain_Chaps_ReturnsFalse()
    {
        // Arrange
        var chapsPaymentStrategy = new ChapsPaymentStrategy();
        var account = new Account { AllowedPaymentSchemes = AllowedPaymentSchemes.Bacs };
        var makePaymentRequest = new MakePaymentRequest();

        // Act
        var result = chapsPaymentStrategy.IsPaymentValid(account, makePaymentRequest);

        // Assert
        result.Should().BeFalse();
    }

    [Fact]
    public void IsPaymentValid_Account_Status_Is_Not_Live_ReturnsFalse()
    {
        // Arrange
        var chapsPaymentStrategy = new ChapsPaymentStrategy();
        var account = new Account { AllowedPaymentSchemes = AllowedPaymentSchemes.Chaps, Status = AccountStatus.Disabled };
        var makePaymentRequest = new MakePaymentRequest();

        // Act
        var result = chapsPaymentStrategy.IsPaymentValid(account, makePaymentRequest);

        // Assert
        result.Should().BeFalse();
    }

    [Fact]
    public void IsPaymentValid_Account_AllowedPaymentSchemes_Contains_Chaps_And_Account_Status_Is_Live_ReturnsTrue()
    {
        // Arrange
        var chapsPaymentStrategy = new ChapsPaymentStrategy();
        var account = new Account { AllowedPaymentSchemes = AllowedPaymentSchemes.Chaps, Status = AccountStatus.Live };
        var makePaymentRequest = new MakePaymentRequest();

        // Act
        var result = chapsPaymentStrategy.IsPaymentValid(account, makePaymentRequest);

        // Assert
        result.Should().BeTrue();
    }
}