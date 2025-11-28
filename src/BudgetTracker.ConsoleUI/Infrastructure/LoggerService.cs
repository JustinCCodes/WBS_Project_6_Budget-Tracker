using BudgetTracker.Domain.Events;
using BudgetTracker.Domain.Services;

namespace BudgetTracker.ConsoleUI.Infrastructure;

// logs transaction details to a log file whenever a transaction is added
public class LoggerService
{
    // folder and file for logs
    private const string LogFolder = "logs";
    private const string LogFile = "logs/transactions.log";

    // dependency injection of TransactionService to subscribe to events
    public LoggerService(TransactionService transactionService)
    {
        // if folder does not exist creates one
        Directory.CreateDirectory(LogFolder);
        // subscribes to the event - calls OnTransactionAdded when a transaction is added
        transactionService.TransactionAdded += OnTransactionAdded;
    }

    // event handler that logs transaction details to the log file
    private void OnTransactionAdded(object? sender, TransactionEventArgs e)
    {
        // gets the transaction from event args
        var t = e.Transaction;

        // creates a log entry with timestamp, type, description, amount, and ID
        string logEntry = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {t.Type}: {t.Description} ({t.Amount:C}) [ID: {t.Id}]{Environment.NewLine}";

        // appends the log entry to the log file
        File.AppendAllText(LogFile, logEntry);
    }
}
