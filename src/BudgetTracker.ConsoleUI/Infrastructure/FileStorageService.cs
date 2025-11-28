using System.Text.Json; // for JsonSerializer
using BudgetTracker.Domain.Interfaces;
using BudgetTracker.Domain.Models;

namespace BudgetTracker.ConsoleUI.Infrastructure;

// primary constructor to create Data folder and uses Interface
public class FileStorageService(string baseFolder = "Data") : IStorageService
{
    // static to avoid recreating it every time
    private static readonly JsonSerializerOptions _options = new() // collection expression
    {
        // to make the JSON prettier
        WriteIndented = true
    };

    // saves transactions to a file named by the date - async to avoid blocking
    public async Task SaveTransactionsAsync(DateOnly date, List<Transaction> transactions)
    {
        // if folder does not exist creates one
        Directory.CreateDirectory(baseFolder);
        // file path with date as file name for uniqueness
        var filePath = Path.Combine(baseFolder, $"{date:yyyy-MM-dd}.json");

        // creates or overwrites the file
        await using var stream = File.Create(filePath);

        // serializes transactions list to JSON and writes to the file
        await JsonSerializer.SerializeAsync(stream, transactions, _options);
    }

    // loads transactions from file named by the date - async to avoid blocking
    public async Task<List<Transaction>> LoadTransactionsAsync(DateOnly date)
    {
        // file path with date as file name for uniqueness
        var filePath = Path.Combine(baseFolder, $"{date:yyyy-MM-dd}.json");

        // if file does not exist returns empty list
        if (!File.Exists(filePath))
        {
            return []; // collection expression
        }

        // reads and deserializes the JSON content from the file
        await using var stream = File.OpenRead(filePath);

        // returns the list of transactions or empty list if deserialization fails
        return await JsonSerializer.DeserializeAsync<List<Transaction>>(stream, _options) ?? [];
    }
}
