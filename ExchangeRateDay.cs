using System;
using System.Collections.Generic;

namespace CurrencyConverter
{
    public class ExchangeRateDay
    {
        public DateTime Date { get; set; }
        public string BaseCurrency { get; set; }
        public Dictionary<string, decimal> Rates { get; set; }

        public ExchangeRateDay()
        {
            Rates = new Dictionary<string, decimal>();
        }

        public decimal GetRate(string currency)
        {
            return Rates.ContainsKey(currency) ? Rates[currency] : 0;
        }
    }
}