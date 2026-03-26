using Microsoft.EntityFrameworkCore;
using EfCore.AuditTrail.Extensions;
using EfCore.AuditTrail.Models;
using SampleApi.Models;

var builder = WebApplicationBuilder.CreateBuilder(args);

// Add services
builder.Services.AddControllers();
builder.Services.AddSwaggerGen();

// Register audit trail services
builder.Services.AddAuditTrail(options =>
{
    options.SystemUserName = "system";
    options.StoreIpAddress = true;
});

// Register DbContext with audit trail
builder.Services.AddDbContext<ApplicationDbContext>(options =>
{
    var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
        ?? "Server=(localdb)\\mssqllocaldb;Database=EfCore.AuditTrail.Sample;Trusted_Connection=true;";
    
    options
        .UseSqlServer(connectionString)
        .AddAuditTrail();
});

var app = builder.Build();

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

// Create database and run migrations on startup
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    await db.Database.EnsureCreatedAsync();
}

app.Run();
