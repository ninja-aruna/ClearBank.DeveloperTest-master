namespace ClearBank.DeveloperTest.Abstract;

public interface IAccountDataStoreFactory
{
    IDataStore CreateAccountDataStore();
}