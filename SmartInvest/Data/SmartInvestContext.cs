
    using System.Collections.Generic;
    using Microsoft.EntityFrameworkCore;
using SmartInvest.Models;

    namespace SmartInvest.Data
    {
        public class SmartInvestContext : DbContext
        {
            public SmartInvestContext(DbContextOptions<SmartInvestContext> options)
            : base(options) { }

            public DbSet<User> Users { get; set; }
            public DbSet<StockQuote> StockQuotes { get; set; }
            public DbSet<Recommendation> Recommendations { get; set; }
        }
    }


