using BudgetTracker.Domain.Models;

namespace BudgetTracker.Domain.Interfaces;

// interface for storage service - defines methods for saving and loading
public interface IStorageService
{
    // saves transactions for specific date
    Task SaveTransactionsAsync(DateOnly date, List<Transaction> transactions);
    // loads transactions for specific date
    Task<List<Transaction>> LoadTransactionsAsync(DateOnly date);
}
