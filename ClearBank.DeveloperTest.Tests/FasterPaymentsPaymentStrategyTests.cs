using ClearBank.DeveloperTest.Concrete;
using FluentAssertions;

namespace ClearBank.DeveloperTest.Tests;

public class FasterPaymentsPaymentStrategyTests
{
    [Fact]
    public void IsPaymentValid_AccountIsNull_ReturnsFalse()
    {
        // Arrange
        var sut = new FasterPaymentsPaymentStrategy();
        var request = new MakePaymentRequest();

        // Act
        var result = sut.IsPaymentValid(null, request);

        // Assert
        result.Should().BeFalse();
    }

    [Fact]
    public void IsPaymentValid_Account_AllowedPaymentSchemes_Does_Not_Contain_FasterPayments_ReturnsFalse()
    {
        // Arrange
        var sut = new FasterPaymentsPaymentStrategy();
        var account = new Account { AllowedPaymentSchemes = AllowedPaymentSchemes.Bacs };
        var request = new MakePaymentRequest();

        // Act
        var result = sut.IsPaymentValid(account, request);

        // Assert
        result.Should().BeFalse();
    }

    [Fact]
    public void IsPaymentValid_Account_Balance_Is_Less_Than_RequestAmount_ReturnsFalse()
    {
        // Arrange
        var sut = new FasterPaymentsPaymentStrategy();
        var account = new Account { AllowedPaymentSchemes = AllowedPaymentSchemes.FasterPayments, Balance = 100 };
        var request = new MakePaymentRequest { Amount = 200 };

        // Act
        var result = sut.IsPaymentValid(account, request);

        // Assert
        result.Should().BeFalse();
    }

    [Fact]
    public void
        IsPaymentValid_Account_Allowed_PaymentSchemes_Contains_Faster_Payments_And_Account_Balance_Is_Greater_Than_Or_Equal_To_Request_Amount_ReturnsTrue()
    {
        // Arrange
        var sut = new FasterPaymentsPaymentStrategy();
        var account = new Account { AllowedPaymentSchemes = AllowedPaymentSchemes.FasterPayments, Balance = 200 };
        var request = new MakePaymentRequest { Amount = 100 };

        // Act
        var result = sut.IsPaymentValid(account, request);

        // Assert
        result.Should().BeTrue();
    }

    [Fact]
    public void
        IsPaymentValid_Account_Allowed_PaymentSchemes_Contains_FasterPayments_And_Account_Balance_Is_Equal_To_Request_Amount_ReturnsTrue()
    {
        // Arrange
        var sut = new FasterPaymentsPaymentStrategy();
        var account = new Account { AllowedPaymentSchemes = AllowedPaymentSchemes.FasterPayments, Balance = 200 };
        var request = new MakePaymentRequest { Amount = 200 };

        // Act
        var result = sut.IsPaymentValid(account, request);

        // Assert
        result.Should().BeTrue();
    }

    [Fact]
    public void
        IsPaymentValid_Account_Allowed_PaymentSchemes_Contains_Faster_Payments_And_Account_Balance_Is_Greater_Than_Request_Amount_ReturnsTrue()
    {
        // Arrange
        var sut = new FasterPaymentsPaymentStrategy();
        var account = new Account { AllowedPaymentSchemes = AllowedPaymentSchemes.FasterPayments, Balance = 200 };
        var request = new MakePaymentRequest { Amount = 100 };

        // Act
        var result = sut.IsPaymentValid(account, request);

        // Assert
        result.Should().BeTrue();
    }
}