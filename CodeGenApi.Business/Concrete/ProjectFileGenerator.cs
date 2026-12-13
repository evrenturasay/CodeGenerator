using CodeGenApi.Common.Dto;
using CodeGenApi.Business.Model;
using CodeGenApi.Business.Interfaces;

namespace CodeGenApi.Business.Concrete;

/// <summary>
/// Üretilen projeyi çalıştırmak için gereken dosyalar: .csproj, Program.cs, appsettings.json, launchSettings.json.
/// </summary>
public class ProjectFileGenerator : IProjectFileGenerator
{
    private const string TargetFramework = "net10.0";
    private const string NpgsqlVersion = "10.0.4";
    private const string SwashbuckleVersion = "11.0.1";

    public IReadOnlyList<GeneratedFile> Generate(GenerationModel model)
    {
        return new List<GeneratedFile>
        {
            new("Program.cs", ProgramFile(model)),
            new("appsettings.json", AppSettingsFile(model)),
            new("Properties/launchSettings.json", LaunchSettingsFile()),
            new($"{model.Namespace}.csproj", ProjectFile(model))
        };
    }

    private static string ProgramFile(GenerationModel model) => $$"""
        using System.Text.Json.Serialization;
        using Microsoft.EntityFrameworkCore;
        using {{model.Namespace}}.Data;

        // Lets DateTime values of any kind be stored in "timestamp without time zone" columns.
        AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);

        var builder = WebApplication.CreateBuilder(args);

        builder.Services.AddControllers()
            .AddJsonOptions(options => options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles);

        builder.Services.AddDbContext<AppDbContext>(options =>
            options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddSwaggerGen();

        var app = builder.Build();

        app.UseSwagger();
        app.UseSwaggerUI();

        app.MapControllers();

        app.Run();

        """;

    private static string AppSettingsFile(GenerationModel model) => $$"""
        {
          "ConnectionStrings": {
            "DefaultConnection": "Host=localhost;Port=5432;Database={{model.DatabaseName}};Username=postgres;Password=YOUR_PASSWORD"
          },
          "Logging": {
            "LogLevel": {
              "Default": "Information",
              "Microsoft.AspNetCore": "Warning"
            }
          },
          "AllowedHosts": "*"
        }

        """;

    private static string LaunchSettingsFile() => """
        {
          "profiles": {
            "http": {
              "commandName": "Project",
              "launchBrowser": true,
              "launchUrl": "swagger",
              "applicationUrl": "http://localhost:5050",
              "environmentVariables": {
                "ASPNETCORE_ENVIRONMENT": "Development"
              }
            }
          }
        }

        """;

    private static string ProjectFile(GenerationModel model) => $$"""
        <Project Sdk="Microsoft.NET.Sdk.Web">

          <PropertyGroup>
            <TargetFramework>{{TargetFramework}}</TargetFramework>
            <Nullable>enable</Nullable>
            <ImplicitUsings>enable</ImplicitUsings>
            <RootNamespace>{{model.Namespace}}</RootNamespace>
          </PropertyGroup>

          <ItemGroup>
            <PackageReference Include="Npgsql.EntityFrameworkCore.PostgreSQL" Version="{{NpgsqlVersion}}" />
            <PackageReference Include="Swashbuckle.AspNetCore" Version="{{SwashbuckleVersion}}" />
          </ItemGroup>

        </Project>

        """;
}
