using AluguelCarros.Api.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// EF SQLite
var conn = builder.Configuration.GetConnectionString("DefaultConnection") ?? "Data Source=aluguelcarros.db";
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(conn)
);

// permitir CORS para front local
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowLocal", policy =>
    {
        policy.AllowAnyHeader()
              .AllowAnyMethod()
              .WithOrigins("http://localhost:5500", "http://127.0.0.1:5500"); // ajuste a porta do seu front
    });
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
    // Não use HTTPS redirection em dev para evitar o erro
}
else
{
    app.UseHttpsRedirection();  // Ative só em produção
}

app.UseCors("AllowLocal");
// app.UseHttpsRedirection();  // Comente ou remova esta linha
app.MapControllers();

app.Run();