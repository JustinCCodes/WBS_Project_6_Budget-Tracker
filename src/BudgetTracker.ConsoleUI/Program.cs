using BudgetTracker.ConsoleUI;
using BudgetTracker.ConsoleUI.Infrastructure;
using BudgetTracker.Domain.Services;
using static System.Console;

// Initialize services
FileStorageService storage = new();
// dependency injection of storage service into TransactionService
TransactionService transactionService = new(storage);
// initializes LoggerService to log transactions
LoggerService logger = new(transactionService);
// initializes UserInterface to interact with user
UserInterface userInterface = new(transactionService);
// subscribes to TransactionAdded event to display a console message when a transaction is added - lambda expression
transactionService.TransactionAdded += (_, args) =>
{
    // changes console text color to green for the log message
    ForegroundColor = ConsoleColor.Green;
    WriteLine($"\n[LOG] Transaction saved: {args.Transaction.Description}");
    ResetColor();
};

// run user interface
await userInterface.RunAsync();

// exit message
WriteLine("Exiting Budget Tracker.");
