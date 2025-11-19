using LasawangIPT.Framework;
using LasawangIPT.Framework.Commands;
using LasawangIPT.Framework.Queries;
using LasawangWpfApp.Stores;
using LasawangWpfApp.ViewModels;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace LasawangWpfApp.HostBuilders;

public static class AddServicesHostBuilderExtension
{
    public static IHostBuilder AddServices(this IHostBuilder hostBuilder)
    {
        hostBuilder.ConfigureServices(services =>
        {
            services.AddSingleton<BananaStore>();
            
            services.AddScoped<CreateBananaCommandHandler>();
            services.AddScoped<UpdateBananaCommandHandler>();
            services.AddScoped<DeleteBananaCommandHandler>();
            services.AddScoped<GetAllBananasQueryHandler>();
            
            services.AddSingleton<MainViewModel>();
            services.AddSingleton<MainWindow>(s => new MainWindow
            {
                DataContext = s.GetRequiredService<MainViewModel>()
            });
        });

        return hostBuilder;
    }
}
