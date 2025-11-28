using System.Text.Json;
using Microsoft.JSInterop;
using BudgetTracker.Domain.Interfaces;
using BudgetTracker.Domain.Models;

namespace BudgetTracker.Blazor.Infrastructure;

public class BrowserStorageService(IJSRuntime js) : IStorageService
{
    private readonly IJSRuntime _js = js;

    public async Task SaveTransactionsAsync(DateOnly date, List<Transaction> transactions)
    {
        string json = JsonSerializer.Serialize(transactions);
        string key = date.ToString("yyyy-MM-dd");
        await _js.InvokeVoidAsync("localStorage.setItem", key, json);
    }

    public async Task<List<Transaction>> LoadTransactionsAsync(DateOnly date)
    {
        string key = date.ToString("yyyy-MM-dd");

        try
        {
            var json = await _js.InvokeAsync<string?>("localStorage.getItem", key);

            if (string.IsNullOrEmpty(json))
            {
                return [];
            }

            return JsonSerializer.Deserialize<List<Transaction>>(json) ?? [];
        }
        catch
        {
            return [];
        }
    }
}
