using System.IO;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace Group03.MusicPlayerApp.Data
{
    /// <summary>
    /// Factory cho EF Core Design-Time Tools (migrations, database commands).
    /// Cho phép ch?y "dotnet ef database update" mà không c?n kh?i ??ng app.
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

            var connectionString = configuration.GetConnectionString("MusicPlayerDb")
                ?? "Server=(localdb)\\MSSQLLocalDB;Database=MusicPlayerDb;Trusted_Connection=True;TrustServerCertificate=True";

            var optionsBuilder = new DbContextOptionsBuilder<MusicPlayerDbContext>();
            optionsBuilder.UseSqlServer(connectionString);

            return new MusicPlayerDbContext(optionsBuilder.Options);
        }
    }
}
