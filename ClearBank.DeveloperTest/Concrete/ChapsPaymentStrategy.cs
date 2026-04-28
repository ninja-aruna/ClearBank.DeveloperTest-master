using ClearBank.DeveloperTest.Abstract;
using ClearBank.DeveloperTest.Types;

namespace ClearBank.DeveloperTest.Concrete;

public class ChapsPaymentStrategy : IPaymentSchemeStrategy
{
    public bool IsPaymentValid(Account account, MakePaymentRequest request)
    {
        return account != null && account.AllowedPaymentSchemes.HasFlag(AllowedPaymentSchemes.Chaps)
                               && account.Status == AccountStatus.Live;
    }
}