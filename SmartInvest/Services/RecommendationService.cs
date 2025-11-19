using SmartInvest.Models;
using SmartInvest.Models;
using SmartInvest.Services;

namespace SmartInvest.Services
{
    public class RecommendationService
    {
        private readonly FinanceService _financeService;

        public RecommendationService(FinanceService financeService)
        {
            _financeService = financeService;
        }

        public async Task<List<Recommendation>> GenerateRecommendations(User user)
        {
            var symbols = new List<string> { "AAPL", "MSFT", "TSLA", "AMZN", "KO" };
            var recommendations = new List<Recommendation>();

            foreach (var symbol in symbols)
            {
                var quote = await _financeService.GetLatestQuoteAsync(symbol);

                string justification = user.Perfil switch
                {
                    RiskProfile.Conservador => quote.Symbol is "KO" or "MSFT"
                        ? "Empresa estable, baja volatilidad."
                        : "No se recomienda por perfil conservador.",

                    RiskProfile.Moderado => quote.Symbol is "AAPL" or "MSFT" or "AMZN"
                        ? "Buena relación riesgo-retorno."
                        : "Podría ser riesgosa para tu perfil.",

                    RiskProfile.Arriesgado => quote.Symbol is "TSLA" or "AMZN"
                        ? "Alta volatilidad y potencial de retorno."
                        : "Demasiado estable para tu perfil.",

                    _ => "Sin perfil definido."
                };

                if (!justification.Contains("No se recomienda"))
                {
                    recommendations.Add(new Recommendation
                    {
                        Symbol = quote.Symbol,
                        Justification = justification,
                        UserId = user.Id
                    });
                }
            }

            return recommendations;
        }
    }
}
