# Budget Tracker

A small budget-tracking project built with .NET 10 and C# 14. This repo contains two front-ends(Blazor not working just experimentation I did):

-   Console (CLI): stores data as JSON files on disk.
-   Blazor: stores data in the browser's Local Storage.

---

## Quick start

### Prerequisites

-   Install the .NET 10 SDK

### Run the Console app (CLI)

1. Open a terminal and change to the console project folder:

```bash
cd src/BudgetTracker.ConsoleUI
```

2. Run the app:

```bash
dotnet run
```

Notes:

-   Data files are created under `src/BudgetTracker.ConsoleUI/data/` using the pattern `YYYY-MM-DD.json`.
-   Logs are written to `src/BudgetTracker.ConsoleUI/logs/transactions.log`.

### Run the Blazor app (Browser)

1. Open a terminal and change to the Blazor project folder:

```bash
cd src/BudgetTracker.Blazor
```

2. Run the app (this will host a local development server):

```bash
dotnet run
```

3. Open the URL printed in the terminal (usually `http://localhost:5xxx`).

Notes:

-   The Blazor app persists data to the browser's Local Storage (Inspect → Application → Local Storage).

## Features

-   Add income and expense transactions with validation.
-   Persistent storage (file based for CLI, Local Storage for Blazor).
-   Daily reports and formatted currency output.
-   Logging of operations (console app).

## Project structure

src/
├── BudgetTracker.Domain/
│ ├── Models/
│ ├── Services/
│ ├── Interfaces/
│ └── Events/
│
├── BudgetTracker.ConsoleUI/
│ ├── Infrastructure/
│ └── UserInterface.cs
│
└── BudgetTracker.Blazor/
├── Infrastructure/
└── Pages/

## Usage (Console)

Typical console flow:

-   Add Transaction: provide a description, a positive amount, and choose type (income/expense).
-   View Transactions: enter a date (YYYY-MM-DD) or press Enter for today.
-   Remove Transaction: list transactions for a date and enter the transaction ID to delete.

## Storage & logs

-   Console app data: `src/BudgetTracker.ConsoleUI/data/`
-   Console logs: `src/BudgetTracker.ConsoleUI/logs/transactions.log`
-   Blazor data: Browser Local Storage

## Tech stack

-   Language: C# 14
-   Framework: .NET 10
-   UI: Console and Blazor
-   Storage: JSON files (System.Text.Json) and browser Local Storage
-   Styling: Bootstrap 5 (Blazor)

