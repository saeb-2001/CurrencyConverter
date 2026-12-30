using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text.Json;

namespace CurrencyConverter
{
    public class CurrencyService : ICurrencyService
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

                DateTime date;
                string dateText = root.GetProperty("date").GetString();
                if (!DateTime.TryParseExact(dateText, "yyyy-MM-dd",
                        CultureInfo.InvariantCulture, DateTimeStyles.None, out date))
                    throw new FormatException("صيغة التاريخ غير صحيحة، يجب أن تكون yyyy-MM-dd");

                string baseCurrency = root.GetProperty("base").GetString();
                if (baseCurrency != "USD")
                    throw new FormatException("العملة المرجعية يجب أن تكون USD");

                ExchangeRateDay day = new ExchangeRateDay();
                day.Date = date;
                day.BaseCurrency = baseCurrency;

                foreach (JsonProperty p in root.GetProperty("rates").EnumerateObject())
                {
                    decimal rate = p.Value.GetDecimal();
                    if (rate <= 0)
                        throw new FormatException("سعر العملة " + p.Name + " يجب أن يكون موجبًا");
                    day.Rates[p.Name] = rate;
                }

                if (!day.Rates.ContainsKey("USD") || day.Rates["USD"] != 1m)
                    throw new FormatException("يجب أن يكون سعر الدولار USD مساويًا 1");

                Days[day.Date] = day;
            }
        }

        public decimal Convert(DateTime date, string from, string to, decimal amount)
        {
            ExchangeRateDay day = Days[date];
            decimal fromRate = day.GetRate(from);
            decimal toRate = day.GetRate(to);
            if (fromRate == 0) return 0;
            return amount * (toRate / fromRate);
        }

        public Tuple<decimal, decimal, decimal> GetStats(string currency)
        {
            decimal min = decimal.MaxValue, max = decimal.MinValue, sum = 0;
            int count = 0;
            foreach (var day in Days.Values)
            {
                if (!day.Rates.ContainsKey(currency)) continue;
                decimal r = day.GetRate(currency);
                if (r < min) min = r;
                if (r > max) max = r;
                sum += r;
                count++;
            }
            if (count == 0) return Tuple.Create(0m, 0m, 0m);
            return Tuple.Create(min, max, sum / count);
        }
    }
}
