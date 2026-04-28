using FluentAssertions;
using System;

namespace ClearBank.DeveloperTest.Tests;

using Concrete;
using Data;
using System.Configuration;

public class AccountDataStoreFactoryTests
{
    [Fact]
    public void CreateAccountDataStore_ThrowsInvalidOperationException_When_DataStoreType_Is_Not_Valid()
    {
        // Arrange
        ConfigurationManager.AppSettings["DataStoreType"] = "SomeOtherType";

        // Act
        Action act = () => new AccountDataStoreFactory().CreateAccountDataStore();

        // Assert
        act.Should().Throw<ArgumentException>();
    }

    [Theory]
    [InlineData("Backup", typeof(BackupAccountDataStore))]
    [InlineData("Current", typeof(AccountDataStore))]
    public void CreateAccountDataStore_Returns_Correct_AccountDataStore_When_DataStoreType_Is_Valid(string dataStore,
        Type dataStoreType)
    {
        // Arrange
        ConfigurationManager.AppSettings["DataStoreType"] = dataStore;

        // Act
        var accountDataStore = new AccountDataStoreFactory().CreateAccountDataStore();

        // Assert
        accountDataStore.Should().BeOfType(dataStoreType);
    }
}
