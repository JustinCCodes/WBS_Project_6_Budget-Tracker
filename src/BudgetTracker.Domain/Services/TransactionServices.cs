using BudgetTracker.Domain.Events;
using BudgetTracker.Domain.Interfaces;
using BudgetTracker.Domain.Models;
using BudgetTracker.Domain.Enums;

namespace BudgetTracker.Domain.Services;

// primary constructor to inject storage service dependency - implements transaction related operations
public class TransactionService(IStorageService storage)
{
    // event triggered when a new transaction is added
    public event EventHandler<TransactionEventArgs>? TransactionAdded;
    // adds a new transaction after validating data
    public async Task AddTransactionAsync(Transaction transaction)
    {
        // validates transaction is not null
        ArgumentNullException.ThrowIfNull(transaction);

        // validates amount is positive
        if (transaction.Type == TransactionType.Income)
        {
            // for income amount must be greater than 0
            ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(transaction.Amount, 0, nameof(transaction.Amount));
        }

        // extracts the date from the transaction
        var date = transaction.Date;
        // loads existing transactions for the date
        var transactions = await storage.LoadTransactionsAsync(date);
        // adds the new transaction to the list
        transactions.Add(transaction);

        // saves the updated transactions list back to storage
        await storage.SaveTransactionsAsync(date, transactions);
        // triggers the TransactionAdded event
        OnTransactionAdded(transaction);
    }

    // retrieves transactions within a date range
    public async Task<List<Transaction>> GetTransactionsAsync(DateOnly startDate, DateOnly endDate)
    {
        // initializes empty list to hold result
        List<Transaction> result = []; // collection expression

        // goes through each date in range
        for (var date = startDate; date <= endDate; date = date.AddDays(1))
        {
            // loads transactions for the date
            var dailyData = await storage.LoadTransactionsAsync(date);
            // adds daily transactions to result list
            result.AddRange(dailyData);
        }
        // returns compiled list of transactions
        return result;
    }

    // removes a transaction by ID for a specific date
    public async Task RemoveTransactionAsync(Guid id, DateOnly date)
    {
        // loads existing transactions for the date
        var transactions = await storage.LoadTransactionsAsync(date);

        // RemoveAll returns the number of items deleted
        int removedCount = transactions.RemoveAll(t => t.Id == id);

        // if no transaction was removed the ID was not found
        if (removedCount == 0)
        {
            // no transaction found with the given ID
            throw new KeyNotFoundException("ID not found.");
        }

        // saves the updated transactions list back to storage
        await storage.SaveTransactionsAsync(date, transactions);
    }

    // helper method to raise TransactionAdded event
    protected virtual void OnTransactionAdded(Transaction transaction)
    {
        // invokes the event if there are subscribers
        TransactionAdded?.Invoke(this, new TransactionEventArgs(transaction));
    }
}
