using BudgetTracker.Domain.Models;

namespace BudgetTracker.Domain.Events;

// DTO for transaction event arguments - inherits from EventArgs
// when Event is fired it sends data
public class TransactionEventArgs(Transaction transaction) : EventArgs
{
    // property to hold transaction data - only getter so read only
    public Transaction Transaction { get; } = transaction;
}
