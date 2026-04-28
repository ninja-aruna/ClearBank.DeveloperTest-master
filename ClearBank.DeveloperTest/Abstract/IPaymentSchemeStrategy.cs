using ClearBank.DeveloperTest.Types;

namespace ClearBank.DeveloperTest.Abstract;

// Common interface for payment scheme strategies
public interface IPaymentSchemeStrategy
{
    bool IsPaymentValid(Account account, MakePaymentRequest request);
}