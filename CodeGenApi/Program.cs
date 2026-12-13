using System.Text.Json.Serialization;
using CodeGenApi.Business;
using CodeGenApi.Data;
using CodeGenApi.DataAccess;
using CodeGenApi.ErrorHandling;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("CodeGenDb")
    ?? throw new InvalidOperationException("Connection string 'CodeGenDb' is missing.");

// Bileşim kökü: interface'lere hangi somut sınıfların verileceği yalnızca burada, katmanların kendi kayıt metotlarıyla belirlenir.
builder.Services
    .AddDataAccess(connectionString)
    .AddBusiness();

builder.Services.AddControllers()
    .AddJsonOptions(options => options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));

builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

await app.Services.MigrateDatabaseAsync();

app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Ön yüz ayrı bir React projesidir (CodeGenApi.Client); bu uygulama yalnızca REST API sunar.
app.MapControllers();

app.Run();
