using SmartInvest.Models;
using SmartInvest.Data;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using System.Text;
using SmartInvest.Data;
using SmartInvest.Models;

namespace SmartInvest.Services
{
    public class UserService
    {
        private readonly SmartInvestContext _context;

        public UserService(SmartInvestContext context)
        {
            _context = context;
        }

        public async Task<User> Register(string username, string password, decimal monto, RiskProfile perfil)
        {
            var user = new User
            {
                Username = username,
                PasswordHash = HashPassword(password),
                MontoAInvertir = monto,
                Perfil = perfil
            };
            _context.Users.Add(user);
            await _context.SaveChangesAsync();
            return user;
        }

        public async Task<User?> Login(string username, string password)
        {
            var hash = HashPassword(password);
            return await _context.Users.FirstOrDefaultAsync(u =>
                u.Username == username && u.PasswordHash == hash);
        }

        private string HashPassword(string password)
        {
            using var sha = SHA256.Create();
            return Convert.ToBase64String(sha.ComputeHash(Encoding.UTF8.GetBytes(password)));
        }
    }
}
