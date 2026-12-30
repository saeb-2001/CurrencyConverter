using System;
using System.Collections.Generic;

namespace CurrencyConverter
{
    public interface ICurrencyService
    {
        SortedList<DateTime, ExchangeRateDay> Days { get; set; }
        List<Tuple<string, string>> Favorites { get; set; }

        void LoadFile(string path);
        decimal Convert(DateTime date, string from, string to, decimal amount);
        Tuple<decimal, decimal, decimal> GetStats(string currency);
    }
}
