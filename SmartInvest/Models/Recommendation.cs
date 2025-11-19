using SmartInvest.Models;

namespace SmartInvest.Models
{
    public class Recommendation
    {
        public int Id { get; set; }
        public string Symbol { get; set; }
        public string Justification { get; set; }
        public int UserId { get; set; }
        public User User { get; set; }
    }
}
