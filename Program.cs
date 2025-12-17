using Bank_Api.Models;
using Microsoft.EntityFrameworkCore.SqlServer;

var builder = WebApplication.CreateBuilder(args);

//builder.Services.AddSingleton<BankStore>();
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContextFactory<BankContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("MoviesContext")?? throw new InvalidOperationException("Connection string not found.")));



var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapControllers();
app.Run();





//var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
//builder.Services.AddDbContext<BankContext>(options =>
//    options.UseSqlServer(connectionString));