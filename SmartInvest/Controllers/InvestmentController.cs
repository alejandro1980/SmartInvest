using Microsoft.AspNetCore.Mvc;
using SmartInvest.Models;
using SmartInvest.Services;
using SmartInvest.Models;
using SmartInvest.Services;

namespace SmartInvest.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class InvestmentController : ControllerBase
    {
        private readonly RecommendationService _recommendationService;

        public InvestmentController(RecommendationService recommendationService)
        {
            _recommendationService = recommendationService;
        }

        [HttpPost("recommend")]
        public async Task<IActionResult> Recommend(User user)
        {
            var recs = await _recommendationService.GenerateRecommendations(user);
            return Ok(recs);
        }
    }
}
