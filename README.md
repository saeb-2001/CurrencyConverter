# Currency Converter System

Visual Programming Final Project - C# Windows Forms

## Login
- Username: Admin
- Password: 123

## Features
- Load exchange rates from 5 JSON files (2026-12-01 to 2026-12-05)
- Display rates in a table by date
- Convert between 11 currencies
- Save favorite currency pairs in memory
- Chart and statistics (Min, Max, Average) vs USD

## Data Structures and OOP
- Dictionary: rates of each day
- SortedList: days sorted by date
- List: currencies and favorites
- Tuple: favorite pairs and statistics
- Classes: ExchangeRateDay, CurrencyService, LoginForm, MainForm

## How to Run
1. Open CurrencyConverter.csproj in Visual Studio
2. Make sure JSON files are in the Data folder
3. Run the project (F5)

## Classes Explanation
- Program: entry point of the application, starts LoginForm
- LoginForm: checks username and password, opens MainForm
- MainForm: main window with Home, Rates, Converter, Favorites and Historical Analysis screens
- ExchangeRateDay: stores one day date and its currency rates
- CurrencyService: loads JSON files, converts amounts, calculates statistics

## Data Structures Explanation
- Dictionary<string, decimal>: currency code to rate for one day, fast lookup by code
- SortedList<DateTime, ExchangeRateDay>: days kept sorted by date automatically
- List<string>: list of currency codes
- List<Tuple<string, string>>: favorite currency pairs
- Tuple: returns Min, Max and Average together from statistics method

## Test Cases
| Test | Input | Expected Result | Status |
| --- | --- | --- | --- |
| Valid login | Admin / 123 | Main screen opens | Pass |
| Invalid login | Admin / 000 | Error message appears | Pass |
| Load data | Open Rates screen | 5 days of rates shown in table | Pass |
| Conversion | 100 USD to EUR | Converted amount shown | Pass |
| Same currency | 50 USD to USD | Result is 50 | Pass |
| Add favorite | USD to EUR | Pair appears in Favorites | Pass |
| Statistics | EUR vs USD | Min, Max, Average and chart shown | Pass |
| Logout | Click Logout | Back to login screen | Pass |

## References
- Microsoft Learn - C# Documentation: https://learn.microsoft.com/en-us/dotnet/csharp/
- Microsoft Learn - Windows Forms: https://learn.microsoft.com/en-us/dotnet/desktop/winforms/
- Microsoft Learn - System.Text.Json: https://learn.microsoft.com/en-us/dotnet/standard/serialization/system-text-json/overview
- Microsoft Learn - Dictionary Class: https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2
- Microsoft Learn - SortedList Class: https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.sortedlist-2
