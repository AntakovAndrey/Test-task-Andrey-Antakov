using DataProcessorService.Repositories.Implementations;
using DataProcessorService.Repositories.Interfaces;
using DataProcessorService.Services.Implementations;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using SharedModels.Configurations;

var host = CreateHostBuilder(args);
host.Build().Run();

static IHostBuilder CreateHostBuilder(string[] args) =>
    Host.CreateDefaultBuilder(args)
        .ConfigureServices((hostContext, services) =>
        {
            services.Configure<DatabaseConnectionConfiguration>(
                hostContext.Configuration.GetSection(nameof(DatabaseConnectionConfiguration)));
            services.Configure<RabbitMqConfiguration>(
                hostContext.Configuration.GetSection(nameof(RabbitMqConfiguration)));
            services.AddTransient<IModuleRepository, ModuleRepository>();
            services.AddSingleton<RabbitMqMessageConsumer>();
            services.AddHostedService<DataProcessorService.Services.Implementations.DataProcessorService>();

        })
        .ConfigureLogging((context, logging) =>
        {
            logging.ClearProviders();
            logging.AddConsole();
            logging.AddDebug();
            logging.AddConfiguration(context.Configuration.GetSection("Logging"));
        });
