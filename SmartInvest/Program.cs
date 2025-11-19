using Microsoft.EntityFrameworkCore;
using SmartInvest.Data;
using SmartInvest.Services;
using Microsoft.EntityFrameworkCore.SqlServer; // Add the using directive to fix CS1061

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<SmartInvestContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<UserService>();
builder.Services.AddScoped<FinanceService>();
builder.Services.AddScoped<RecommendationService>();
builder.Services.AddHttpClient<FinanceService>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.MapControllers();

app.Run();