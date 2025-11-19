using System.Net.Http.Json;
using SmartInvest.Models;

namespace SmartInvest.Services
{
    public class FinanceService
    {
        private readonly HttpClient _httpClient;

        public FinanceService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<StockQuote> GetLatestQuoteAsync(string symbol)
        {
            // Simulación: en la práctica usarías una API real
            return new StockQuote
            {
                Symbol = symbol,
                Date = DateTime.Now,
                Close = 150.45m,
                Open = 148.90m,
                High = 152.00m,
                Low = 147.80m,
                Volume = 3500000
            };
        }
    }
}
