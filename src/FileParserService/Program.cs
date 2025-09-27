using FileParserService.Configurations;
using FileParserService.Services.Implementations;
using FileParserService.Services.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using SharedModels.Configurations;

var host = CreateHostBuilder(args);
host.Build().Run();

var services = new ServiceCollection();

static IHostBuilder CreateHostBuilder(string[] args) =>
    Host.CreateDefaultBuilder(args)
        .ConfigureServices((hostContext, services) =>
        {
            services.Configure<FileParserConfiguration>(
                hostContext.Configuration.GetSection("FileParserConfiguration"));
            services.Configure<RabbitMqConfiguration>(
                hostContext.Configuration.GetSection("RabbitMqConfiguration"));
            services.AddTransient<IInnerXmlTypeResolver, InnerXmlTypeResolver>();
            services.AddTransient<IFileParser, FileParser>();
            services.AddSingleton<IMessagePublisher, RabbitMqMessagePublisher>();
            services.AddHostedService<FileMonitor>();
        })
        .ConfigureLogging((context, logging) =>
        {
            logging.ClearProviders();
            logging.AddConsole();
            logging.AddDebug();
            logging.AddConfiguration(context.Configuration.GetSection("Logging"));
        });
