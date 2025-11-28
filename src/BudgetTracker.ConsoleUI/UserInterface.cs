using System.Text;
using BudgetTracker.Domain.Models;
using BudgetTracker.Domain.Enums;
using BudgetTracker.Domain.Services;
using static System.Console;
using static System.ConsoleColor;

namespace BudgetTracker.ConsoleUI;

public class UserInterface(TransactionService transactionService)
{
    private const ConsoleColor Primary = Blue;
    private const ConsoleColor Accent = White;
    private const ConsoleColor Text = Gray;
    private const ConsoleColor Border = DarkGray;
    private const ConsoleColor Error = Red;
    private const ConsoleColor Success = DarkGreen;
    private const ConsoleColor HighlightBg = DarkCyan;
    private const ConsoleColor Warning = Yellow;

    public async Task RunAsync()
    {
        CursorVisible = false;
        await RunBootSequence();

        string[] menuOptions = ["NEW TRANSACTION", "VIEW HISTORY", "DELETE ENTRY", "EXIT APPLICATION"];
        int selectedIndex = 0;

        while (true)
        {
            Clear();
            DrawHeader();
            selectedIndex = HandleMenu(menuOptions, selectedIndex);

            switch (selectedIndex)
            {
                case 0: await AddTransactionUI(); break;
                case 1: await ViewTransactionsUI(); break;
                case 2: await RemoveTransactionUI(); break;
                case 3: await RunShutdownSequence(); return;
            }
        }
    }

    private static int HandleMenu(string[] options, int currentIndex)
    {
        CursorVisible = false;

        while (true)
        {
            SetCursorPosition(0, 0);
            DrawHeader();

            int menuStartLine = CursorTop;

            SetCursorPosition(0, menuStartLine);

            for (int i = 0; i < options.Length; i++)
            {
                Write(new string(' ', BufferWidth));
                WriteLine();
            }

            SetCursorPosition(0, menuStartLine);

            for (int i = 0; i < options.Length; i++)
            {
                string label = options[i].PadRight(20);

                if (i == currentIndex)
                {
                    ForegroundColor = White;
                    Write("  \u2192 ");
                    BackgroundColor = HighlightBg;
                    Write($" {label} ");
                    ResetColor();
                    WriteLine();
                }
                else
                {
                    ForegroundColor = DarkGray;
                    Write($"    {label} ");
                    WriteLine();
                }
            }

            var key = ReadKey(true).Key;
            switch (key)
            {
                case ConsoleKey.UpArrow:
                    currentIndex--;
                    if (currentIndex < 0) currentIndex = options.Length - 1;
                    break;
                case ConsoleKey.DownArrow:
                    currentIndex++;
                    if (currentIndex >= options.Length) currentIndex = 0;
                    break;
                case ConsoleKey.Enter:
                    return currentIndex;
                case ConsoleKey.Escape:
                    break;
            }
        }
    }

    private static void DrawHeader()
    {
        SetCursorPosition(0, 0);
        ForegroundColor = Primary;
        WriteLine("""
        ╔═══════════════════════════════════════════════╗
        ║           PERSONAL FINANCE MANAGER            ║
        ╚═══════════════════════════════════════════════╝
        """);
        ForegroundColor = DarkGray;
        WriteLine($" DATE: {DateTime.Now:D}");
        WriteLine(new string('─', 50));
    }

    private static void DrawTable(List<Transaction> transactions)
    {
        const int W1 = 34;
        const int W2 = 12;
        const int W3 = 18;

        string lineTop = $"┌{new string('─', W1)}┬{new string('─', W2)}┬{new string('─', W3)}┐";
        string lineMid = $"├{new string('─', W1)}┼{new string('─', W2)}┼{new string('─', W3)}┤";
        string lineBot = $"└{new string('─', W1)}┴{new string('─', W2)}┴{new string('─', W3)}┘";

        ForegroundColor = Border;
        WriteLine(lineTop);

        Write("│ ");
        ForegroundColor = Warning;
        Write("Reference ID".PadRight(W1 - 1));
        ForegroundColor = Border;

        Write("│ ");
        ForegroundColor = Warning;
        Write("Category".PadRight(W2 - 1));
        ForegroundColor = Border;

        Write("│ ");
        ForegroundColor = Warning;
        Write("Amount".PadRight(W3 - 1));
        ForegroundColor = Border;

        WriteLine("│");

        WriteLine(lineMid);

        foreach (var t in transactions)
        {
            var color = t.Type == TransactionType.Income ? Green : Red;

            ForegroundColor = Border; Write("│");

            ForegroundColor = Gray;
            Write($" {t.Id.ToString("N")} ");

            ForegroundColor = Border; Write("│");

            ForegroundColor = color;
            Write($" {t.Type.ToString().PadRight(10)} ");

            ForegroundColor = Border; Write("│");

            ForegroundColor = Accent;
            Write($" {t.Amount.ToString("C").PadLeft(16)} ");

            ForegroundColor = Border; WriteLine("│");

            ForegroundColor = Border; Write("│");

            string prefix = $" └── {t.Date:dd/MM}: ";
            int available = W1 - prefix.Length;

            string desc = t.Description.Length > available
                ? t.Description[..(available - 3)] + "..."
                : t.Description;

            ForegroundColor = DarkGray;
            Write(prefix);
            ForegroundColor = Accent;
            Write(desc.PadRight(available));

            ForegroundColor = Border; Write("│");
            Write(new string(' ', W2));

            ForegroundColor = Border; Write("│");
            Write(new string(' ', W3));

            ForegroundColor = Border; WriteLine("│");

            WriteLine(lineMid);
        }

        if (transactions.Count > 0) SetCursorPosition(0, CursorTop - 1);
        WriteLine(lineBot);
        ResetColor();
    }

    private static async Task RunBootSequence()
    {
        Clear();
        CursorVisible = false;
        ForegroundColor = Primary;

        string[] logs = ["Loading User Settings...", "Connecting to Storage...", "Synchronizing...", "Ready."];

        foreach (var log in logs)
        {
            Write($" {log}");
            await Task.Delay(Random.Shared.Next(200, 400));
            Write("\r" + new string(' ', 50) + "\r");
            WriteLine($" \u221A {log}");
            await Task.Delay(100);
        }
        await Task.Delay(500);
        Clear();
    }

    private async Task AddTransactionUI()
    {
        Clear();
        DrawHeader();
        ForegroundColor = Accent;
        WriteLine(" NEW TRANSACTION ENTRY [ESC: Cancel]");
        WriteLine(new string('─', 50));

        string? desc;
        while (true)
        {
            desc = FancyInput("Name");
            if (desc is null) return;

            if (!string.IsNullOrWhiteSpace(desc) && desc.All(c => char.IsLetterOrDigit(c) || char.IsWhiteSpace(c)))
            {
                break;
            }
            PrintError("Invalid input. Please use letters and numbers only.");
        }

        decimal amount;
        while (true)
        {
            string? amtStr = FancyInput("Amount");
            if (amtStr is null) return;

            if (decimal.TryParse(amtStr, out amount))
            {
                if (amount > 0) break;
                PrintError("Amount must be positive.");
                continue;
            }
            PrintError("Invalid format. Please enter a number.");
        }

        TransactionType type;
        while (true)
        {
            string? typeStr = FancyInput("Type (I=Income / E=Expense)");
            if (typeStr is null) return;

            if (typeStr.Equals("I", StringComparison.OrdinalIgnoreCase))
            {
                type = TransactionType.Income;
                break;
            }
            else if (typeStr.Equals("E", StringComparison.OrdinalIgnoreCase))
            {
                type = TransactionType.Expense;
                break;
            }

            PrintError("Please select 'I' for Income or 'E' for Expense.");
        }

        Transaction t = new(Guid.NewGuid(), desc, amount, type, DateTime.Now, DateOnly.FromDateTime(DateTime.Now));

        try
        {
            await transactionService.AddTransactionAsync(t);
            PrintSuccess("Transaction saved successfully.");
        }
        catch (Exception ex)
        {
            PrintError($"Error saving data: {ex.Message}");
        }

        Pause();
    }

    private async Task ViewTransactionsUI()
    {
        Clear();
        DrawHeader();
        ForegroundColor = Accent;
        WriteLine(" VIEW TRANSACTION HISTORY [ESC: Back]");
        WriteLine(new string('─', 50));

        string? dateStr = FancyInput("Select Date (DD.MM.YYYY) [Enter=Today]");
        if (dateStr is null) return;

        DateOnly date;
        if (string.IsNullOrWhiteSpace(dateStr))
        {
            date = DateOnly.FromDateTime(DateTime.Now);
        }
        else if (!DateOnly.TryParseExact(dateStr, "dd.MM.yyyy", null, System.Globalization.DateTimeStyles.None, out date))
        {
            PrintError("Invalid date format. Please use dd.MM.yyyy");
            Pause(); return;
        }

        var transactions = await transactionService.GetTransactionsAsync(date, date);

        WriteLine();
        if (transactions is [])
        {
            PrintError("No records found for this date.");
        }
        else
        {
            DrawTable(transactions);
            var net = transactions.Sum(t => t.Type == TransactionType.Income ? t.Amount : -t.Amount);
            ForegroundColor = net >= 0 ? Success : Error;
            WriteLine($"\n DAILY BALANCE: {net:C}");
        }
        Pause();
    }

    private async Task RemoveTransactionUI()
    {
        Clear();
        DrawHeader();
        ForegroundColor = Accent;
        WriteLine(" DELETE TRANSACTION [ESC: Back]");
        WriteLine(new string('─', 50));

        string? dateStr = FancyInput("Select Date (DD.MM.YYYY) [Enter=Today]");
        if (dateStr is null) return;

        DateOnly date;
        if (string.IsNullOrWhiteSpace(dateStr))
        {
            date = DateOnly.FromDateTime(DateTime.Now);
        }
        else if (!DateOnly.TryParseExact(dateStr, "dd.MM.yyyy", null, System.Globalization.DateTimeStyles.None, out date))
        {
            PrintError("Invalid date format.");
            Pause(); return;
        }

        var list = await transactionService.GetTransactionsAsync(date, date);
        if (list is [])
        {
            PrintError("No records to delete.");
            Pause(); return;
        }

        DrawTable(list);

        while (true)
        {
            string? idStr = FancyInput("Enter Reference ID (Full GUID)");

            if (idStr is null) return;

            if (Guid.TryParse(idStr, out var id))
            {
                try
                {
                    await transactionService.RemoveTransactionAsync(id, date);
                    PrintSuccess("Record deleted.");
                    break;
                }
                catch (KeyNotFoundException)
                {
                    PrintError("ID not found. Please check the ID and try again.");
                }
            }
            else
            {
                PrintError("Invalid ID format.");
            }
        }

        Pause();
    }

    private static async Task RunShutdownSequence()
    {
        Clear();
        ForegroundColor = Primary;
        WriteLine("Saving preferences...");
        await Task.Delay(400);
        WriteLine("Closing storage connections...");
        await Task.Delay(400);
        WriteLine("Goodbye!");
        ResetColor();
        await Task.Delay(500);
        Clear();
    }

    private static string? FancyInput(string label)
    {
        ForegroundColor = Primary;
        Write($" > {label}: ");
        ForegroundColor = Accent;

        StringBuilder buffer = new();
        CursorVisible = true;

        while (true)
        {
            var keyInfo = ReadKey(intercept: true);

            if (keyInfo.Key == ConsoleKey.Escape) { CursorVisible = false; return null; }
            if (keyInfo.Key == ConsoleKey.Enter) { WriteLine(); CursorVisible = false; return buffer.ToString(); }
            if (keyInfo.Key == ConsoleKey.Backspace)
            {
                if (buffer.Length > 0) { buffer.Length--; Write("\b \b"); }
                continue;
            }
            if (!char.IsControl(keyInfo.KeyChar))
            {
                buffer.Append(keyInfo.KeyChar);
                Write(keyInfo.KeyChar);
            }
        }
    }

    private static void PrintSuccess(string msg) { ForegroundColor = Success; WriteLine($" \u2714 {msg}"); ResetColor(); }
    private static void PrintError(string msg) { ForegroundColor = Error; WriteLine($" \u2718 {msg}"); ResetColor(); }
    private static void Pause() { ForegroundColor = DarkGray; WriteLine("\n Press any key to continue..."); ReadKey(true); }
}
