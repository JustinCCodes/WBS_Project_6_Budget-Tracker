using BudgetTracker.Domain.Enums;

namespace BudgetTracker.Domain.Models;

public record Transaction(
    Guid Id, // unique identifier for transaction - gets generated when transaction is created
    string Description, // brief description of transaction
    decimal Amount, // monetary value of transaction
    TransactionType Type, // type of transaction - income or expense
    DateTime CreatedAt, // timestamp when transaction was created - gets generated when transaction is created
    DateOnly Date // date of transaction - gets generated when transaction is created
);
