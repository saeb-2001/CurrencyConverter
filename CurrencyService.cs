using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace CurrencyConverter
{
    public class CurrencyService: ICurrencyService
    {
        public SortedList<DateTime, ExchangeRateDay> Days { get; set; }
        public List<Tuple<string, string>> Favorites { get; set; }

        public CurrencyService()
        {
            Days = new SortedList<DateTime, ExchangeRateDay>();
            Favorites = new List<Tuple<string, string>>();
        }

        public void LoadFile(string path)
        {
            string json = File.ReadAllText(path);
            using (JsonDocument doc = JsonDocument.Parse(json))
            {
                JsonElement root = doc.RootElement;
                ExchangeRateDay day = new ExchangeRateDay();
                day.Date = DateTime.Parse(root.GetProperty("date").GetString());
                day.BaseCurrency = root.GetProperty("base").GetString();

                foreach (JsonProperty p in root.GetProperty("rates").EnumerateObject())
                {
                    day.Rates[p.Name] = p.Value.GetDecimal();
                }
                Days[day.Date] = day;
            }
        }

        public decimal Convert(DateTime date, string from, string to, decimal amount)
        {
            ExchangeRateDay day = Days[date];
            decimal fromRate = day.GetRate(from);
            decimal toRate = day.GetRate(to);
            if (fromRate == 0) return 0;
            return amount / fromRate * toRate;
        }

        public Tuple<decimal, decimal, decimal> GetStats(string currency)
        {
            decimal min = decimal.MaxValue, max = decimal.MinValue, sum = 0;
            foreach (var day in Days.Values)
            {
                decimal r = day.GetRate(currency);
                if (r < min) min = r;
                if (r > max) max = r;
                sum += r;
            }
            decimal avg = Days.Count > 0 ? sum / Days.Count : 0;
            return Tuple.Create(min, max, avg);
        }
    }
}
