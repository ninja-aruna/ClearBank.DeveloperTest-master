using ClearBank.DeveloperTest.Services;
using FluentAssertions;

namespace ClearBank.DeveloperTest.Tests;

public class PaymentServiceTests
{
    [Fact]
    public void MakePayment_WhenCalled_UsesCorrectDataStore()
    {
        // Arrange
        var request = new MakePaymentRequest();
        var dataStore = new Mock<IDataStore>();
        var paymentSchemeStrategy = new Mock<IPaymentSchemeStrategy>();
        var accountDataStoreFactory = new Mock<IAccountDataStoreFactory>();
        accountDataStoreFactory.Setup(x => x.CreateAccountDataStore()).Returns(dataStore.Object);

        var paymentService = new PaymentService(dataStore.Object, paymentSchemeStrategy.Object, accountDataStoreFactory.Object);

        // Act
        paymentService.MakePayment(request);

        // Assert
        dataStore.Verify(x => x.GetAccount(It.IsAny<string>()), Times.Once);
        dataStore.VerifyNoOtherCalls();
    }


    [Fact]
    public void MakePayment_WhenCalled_ReturnsMakePaymentResult()
    {
        // Arrange
        var request = new MakePaymentRequest();
        var dataStore = new Mock<IDataStore>();
        var paymentSchemeStrategy = new Mock<IPaymentSchemeStrategy>();
        var accountDataStoreFactory = new Mock<IAccountDataStoreFactory>();
        accountDataStoreFactory.Setup(x => x.CreateAccountDataStore()).Returns(dataStore.Object);

        var paymentService = new PaymentService(dataStore.Object, paymentSchemeStrategy.Object, accountDataStoreFactory.Object);

        // Act
        var result = paymentService.MakePayment(request);

        // Assert
        result.Should().BeOfType<MakePaymentResult>();
    }


    [Fact]
    public void MakePayment_WhenCalled_ReturnsMakePaymentResultWithSuccessFalse()
    {
        // Arrange
        var request = new MakePaymentRequest();
        var dataStore = new Mock<IDataStore>();
        var paymentSchemeStrategy = new Mock<IPaymentSchemeStrategy>();
        var accountDataStoreFactory = new Mock<IAccountDataStoreFactory>();
        accountDataStoreFactory.Setup(x => x.CreateAccountDataStore()).Returns(dataStore.Object);

        var paymentService = new PaymentService(dataStore.Object, paymentSchemeStrategy.Object, accountDataStoreFactory.Object);
        paymentSchemeStrategy.Setup(x => x.IsPaymentValid(It.IsAny<Account>(), It.IsAny<MakePaymentRequest>()))
            .Returns(false);

        // Act
        var result = paymentService.MakePayment(request);

        // Assert
        result.Success.Should().BeFalse();
    }

    [Theory]
    [InlineData(PaymentScheme.Bacs)]
    [InlineData(PaymentScheme.FasterPayments)]
    [InlineData(PaymentScheme.Chaps)]
    public void MakePayment_WhenCalled_ReturnsMakePaymentResultWithSuccessTrueWhenIsPaymentValidReturnsFalse(PaymentScheme paymentScheme)
    {
        // Arrange
        var request = new MakePaymentRequest();
        var dataStore = new Mock<IDataStore>();
        var paymentSchemeStrategy = new Mock<IPaymentSchemeStrategy>();
        paymentSchemeStrategy.Setup(x => x.IsPaymentValid(It.IsAny<Account>(), It.IsAny<MakePaymentRequest>()))
            .Returns(false);
        var accountDataStoreFactory = new Mock<IAccountDataStoreFactory>();
        accountDataStoreFactory.Setup(x => x.CreateAccountDataStore()).Returns(dataStore.Object);

        var paymentService = new PaymentService(dataStore.Object, paymentSchemeStrategy.Object, accountDataStoreFactory.Object);
        request.PaymentScheme = paymentScheme;

        // Act
        var result = paymentService.MakePayment(request);

        // Assert
        result.Success.Should().BeFalse();
        dataStore.Verify(x => x.GetAccount(It.IsAny<string>()), Times.Once);
        dataStore.VerifyNoOtherCalls();
    }

    [Theory]
    [InlineData(PaymentScheme.Bacs)]
    [InlineData(PaymentScheme.FasterPayments)]
    [InlineData(PaymentScheme.Chaps)]
    public void MakePayment_WhenCalled_ReturnsMakePaymentResultWithSuccessTrueWhenIsPaymentValidReturnsTrue(PaymentScheme paymentScheme)
    {
        // Arrange
        var request = new MakePaymentRequest();
        var dataStore = new Mock<IDataStore>();
        var paymentSchemeStrategy = new Mock<IPaymentSchemeStrategy>();
        paymentSchemeStrategy.Setup(x => x.IsPaymentValid(It.IsAny<Account>(), It.IsAny<MakePaymentRequest>()))
            .Returns(true);
        var accountDataStoreFactory = new Mock<IAccountDataStoreFactory>();
        accountDataStoreFactory.Setup(x => x.CreateAccountDataStore()).Returns(dataStore.Object);
        dataStore.Setup(x => x.GetAccount(It.IsAny<string>())).Returns(new Account());

        var paymentService = new PaymentService(dataStore.Object, paymentSchemeStrategy.Object, accountDataStoreFactory.Object);
        request.PaymentScheme = paymentScheme;

        // Act
        var result = paymentService.MakePayment(request);

        // Assert
        result.Success.Should().BeTrue();
        dataStore.Verify(x => x.GetAccount(It.IsAny<string>()), Times.Once);
        dataStore.Verify(x => x.UpdateAccount(It.IsAny<Account>()), Times.Once);
        dataStore.VerifyNoOtherCalls();
    }
}