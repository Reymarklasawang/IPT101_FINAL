using LasawangIPT.Framework;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace LasawangWpfApp.HostBuilders;

public static class AddDbContextHostBuilderExtension
{
    public static IHostBuilder AddDbContext(this IHostBuilder hostBuilder)
    {
        hostBuilder.ConfigureServices((context, services) =>
        {
            string connectionString = context.Configuration.GetConnectionString("DefaultConnection")!;
            services.AddDbContext<BananaDbContext>(options =>
            {
                options.UseSqlServer(connectionString);
            });
        });

        return hostBuilder;
    }
}
