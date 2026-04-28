using ClearBank.DeveloperTest.Abstract;
using ClearBank.DeveloperTest.Data;
using ClearBank.DeveloperTest.Types;
using System;
using System.Configuration;

namespace ClearBank.DeveloperTest.Concrete;

public class AccountDataStoreFactory : IAccountDataStoreFactory
{
    public IDataStore CreateAccountDataStore()
    {
        var dataStoreType = Enum.Parse(typeof(DataStoreType),
            ConfigurationManager.AppSettings["DataStoreType"] ??
            throw new ArgumentException("Unable to map DataStore type", paramName: nameof(DataStoreType)));

        if (dataStoreType.Equals(DataStoreType.Backup))
        {
            return new BackupAccountDataStore();
        }

        return new AccountDataStore();
    }
}