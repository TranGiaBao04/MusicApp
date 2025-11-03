using System;
using System.IO;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace Group03.MusicPlayerApp.Data
{
    /// <summary>
    /// Factory cho EF Core Design-Time Tools (migrations, database commands).
    /// Cho ph�p ch?y "dotnet ef database update" m� kh�ng c?n kh?i ??ng app.
    /// </summary>
    public class MusicPlayerDbContextFactory : IDesignTimeDbContextFactory<MusicPlayerDbContext>
    {
        public MusicPlayerDbContext CreateDbContext(string[] args)
        {
            // ??c connection string t? appsettings.json
            var basePath = AppDomain.CurrentDomain.BaseDirectory;
            var configuration = new ConfigurationBuilder()
                  .SetBasePath(basePath)
      .AddJsonFile("appsettings.json", optional: false)
           .AddJsonFile("appsettings.Development.json", optional: true)
      .AddJsonFile("appsettings.Local.json", optional: true)
         .AddEnvironmentVariables()
           .Build();

            // Priority:
            // 1) Environment variable MUSICPLAYERAPP_CONNECTION_STRING (recommended for deployments)
            // 2) appsettings connection string "MusicPlayerDb"
            // 3) Fallback (developer machine SQL Server instance with provided credentials)
            var connectionString = Environment.GetEnvironmentVariable("MUSICPLAYERAPP_CONNECTION_STRING")
                ?? configuration.GetConnectionString("MusicPlayerDb")
                ?? "Server=DESKTOP-STT9NOM;Database=MusicPlayerDb;User Id=sa;Password=12345;Encrypt=True;TrustServerCertificate=True";

            var optionsBuilder = new DbContextOptionsBuilder<MusicPlayerDbContext>();
            optionsBuilder.UseSqlServer(connectionString);

            return new MusicPlayerDbContext(optionsBuilder.Options);
        }
    }
}
