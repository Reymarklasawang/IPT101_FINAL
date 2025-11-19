using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
using System.IO;

namespace LasawangIPT.Framework;

public class BananaDbContextFactory : IDesignTimeDbContextFactory<BananaDbContext>
{
    public BananaDbContext CreateDbContext(string[] args)
    {
        // Read connection string from appsettings.json
        var configuration = new ConfigurationBuilder()
            .SetBasePath(Path.Combine(Directory.GetCurrentDirectory(), "..", "LasawangWpfApp"))
            .AddJsonFile("appsettings.json", optional: false)
            .Build();

        var connectionString = configuration.GetConnectionString("DefaultConnection");

        var optionsBuilder = new DbContextOptionsBuilder<BananaDbContext>();
        optionsBuilder.UseSqlServer(connectionString);

        return new BananaDbContext(optionsBuilder.Options);
    }
}
