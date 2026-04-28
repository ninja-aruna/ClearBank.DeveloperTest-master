using ClearBank.DeveloperTest.Abstract;
using ClearBank.DeveloperTest.Concrete;
using ClearBank.DeveloperTest.Types;
using System;

namespace ClearBank.DeveloperTest.Services
{
    public class PaymentService : IPaymentService
    {
        private IPaymentSchemeStrategy _paymentStrategy;
        private static IDataStore _accountDataStore;
        private readonly IAccountDataStoreFactory _accountDataStoreFactory;

        public PaymentService(IDataStore accountDataStore, IPaymentSchemeStrategy paymentStrategy,
            IAccountDataStoreFactory accountDataStoreFactory)
        {
            _accountDataStore = accountDataStore;
            _paymentStrategy = paymentStrategy;
            _accountDataStoreFactory = accountDataStoreFactory;
        }

        public MakePaymentResult MakePayment(MakePaymentRequest request)
        {
            _accountDataStore = _accountDataStoreFactory.CreateAccountDataStore();

            // Initialize the appropriate payment strategy based on the payment scheme
            _paymentStrategy ??= InitPaymentStrategy(request);

            var account = _accountDataStore.GetAccount(request.DebtorAccountNumber);

            var result = new MakePaymentResult
            {
                Success = true
            };

            result.Success = _paymentStrategy.IsPaymentValid(account, request);

            if (result.Success)
            {
                UpdateAccountBalance(request, account);
            }

            return result;
        }

        private static IPaymentSchemeStrategy InitPaymentStrategy(MakePaymentRequest request)
        {
            IPaymentSchemeStrategy toReturn = request.PaymentScheme switch
            {
                PaymentScheme.Bacs => new BacsPaymentStrategy(),
                PaymentScheme.FasterPayments => new FasterPaymentsPaymentStrategy(),
                PaymentScheme.Chaps => new ChapsPaymentStrategy(),
                _ => throw new NotImplementedException()
            };

            return toReturn;
        }

        private static void UpdateAccountBalance(MakePaymentRequest request, Account account)
        {
            account.Balance -= request.Amount;
            _accountDataStore.UpdateAccount(account);
        }
    }
}
