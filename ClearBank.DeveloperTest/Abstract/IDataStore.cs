using ClearBank.DeveloperTest.Types;

namespace ClearBank.DeveloperTest.Abstract;

public interface IDataStore
{
    Account GetAccount(string accountNumber);

    void UpdateAccount(Account account);
}