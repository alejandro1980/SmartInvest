using Microsoft.AspNetCore.Identity;

namespace SmartInvest.Models
{
    public enum RiskProfile
    {
        Conservador = 1,
        Moderado = 2,
        Arriesgado = 3
    }

    public class User
    {
        public int Id { get; set; }
        public string Username { get; set; }
        public string PasswordHash { get; set; }
        public decimal MontoAInvertir { get; set; }
        public RiskProfile Perfil { get; set; }

        public void register() { }
        public void iniciarSesion(string Username, string PasswordHash) { }
        public void updateInvestProfile() { }
    }
}
