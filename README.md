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