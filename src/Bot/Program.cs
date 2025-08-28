using System.Reflection;
using Application.Services.Abstractions;
using Application.Services.Concrete;
using Bot.Extentions;
using Bot.Services;
using Domain.IRepositories;
using Domain.Options;
using Infrastructure.Databases.Abstract;
using Infrastructure.Databases.Concrete;
using Infrastructure.Repositories;
using Infrastructure.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using QuestPDF.Infrastructure;
using Telegram.Bot;

Console.WriteLine(" Container started");

try
{
// Host - .Net core application base
    var builder = Host.CreateApplicationBuilder(args);

    builder.Configuration.AddJsonFile("appsettings.json");
    builder.Configuration.AddJsonFile("appsettings.Development.json", optional: true);



//Logging
    builder.Services.AddSerilogLogging(builder.Configuration);

// Telegram - Read from environment variable or config
    var botToken = Environment.GetEnvironmentVariable("TELEGRAM_BOT_TOKEN_SECRET") ??
                   builder.Configuration["Telegram:BotToken"];
    ;

    if (string.IsNullOrEmpty(botToken))
    {
        throw new ArgumentException(
            "Bot token not found. Please set TELEGRAM_BOT_TOKEN_SECRET environment variable or create appsettings.Development.json");
    }



    builder.Services.AddSingleton<ITelegramBotClient>(new TelegramBotClient(botToken));
    builder.Services.AddHostedService<TelegramBot>();

//MediatR
    var applicationAssembly = Assembly.Load("Application");
    builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(applicationAssembly));

// Options with environment variable support
    var openAiApiKey = Environment.GetEnvironmentVariable("OPENAI_API_KEY_SECRET") ??
                       builder.Configuration["OpenAI:ApiKey"];

    if (string.IsNullOrEmpty(openAiApiKey))
    {
        throw new ArgumentException(
            "OpenAI token not found. Please set OPENAI_API_KEY_SECRET environment variable or create appsettings.Development.json");
    }

    var mindeeApiKey = Environment.GetEnvironmentVariable("MINDEE_API_KEY_SECRET") ??
                       builder.Configuration["Mindee:ApiKey"];

    if (string.IsNullOrEmpty(mindeeApiKey))
    {
        throw new ArgumentException(
            "Mindee token not found. Please set MINDEE_API_KEY_SECRET environment variable or create appsettings.Development.json");
    }

// Database connection string
    var connectionString = Environment.GetEnvironmentVariable("AZURE_SQL_CONNECTION_STRING_SECRET") ??
                           builder.Configuration.GetConnectionString("AzureSql");

    if (string.IsNullOrEmpty(connectionString))
    {
        throw new ArgumentException(
            "Database connection string not found. Please set AZURE_SQL_CONNECTION_STRING_SECRET environment variable or add it to configuration");
    }

    builder.Services.Configure<OpenAiOptions>(options => options.ApiKey = openAiApiKey);
    builder.Services.Configure<MindeeOptions>(options => options.ApiKey = mindeeApiKey);

// Add connection string to configuration
    builder.Configuration["ConnectionStrings:AzureSql"] = connectionString;

//Services
    builder.Services.AddScoped<IAiChatService, OpenAiService>();
    builder.Services.AddScoped<IOcrService, MindeeService>();
    builder.Services.AddScoped<IPdfService, PdfService>();
    builder.Services.AddScoped<IUserService, UserService>();
    builder.Services.AddScoped<IPhotoService, PhotoService>();
    builder.Services.AddScoped<IPassportService, PassportService>();
    builder.Services.AddScoped<IVRCService, VRCService>();
    builder.Services.AddScoped<IPolicyService, PolicyService>();
    builder.Services.AddScoped<IAdminService, AdminService>();
    builder.Services.AddScoped<ILoggingService, LoggingService>();

//Repositories 
    builder.Services.AddScoped<IUserRepository, UserRepository>();
    builder.Services.AddScoped<IPassportRepository, PassportRepository>();
    builder.Services.AddScoped<IVRCRepository, VRCRepository>();
    builder.Services.AddScoped<IDocumentRepository, DocumentRepository>();
    builder.Services.AddScoped<IPolicyRepository, PolicyRepository>();
    builder.Services.AddScoped<IConversationRepository, ConversationRepository>();
    builder.Services.AddScoped<IAuditLogRepository, AuditLogRepository>();
    builder.Services.AddScoped<IAdminUserRepository, AdminUserRepository>();


//Database
    builder.Services.AddScoped<IDatabase, AzureSqlDbConnection>();

//Licenses 
    QuestPDF.Settings.License = LicenseType.Community;


    var host = builder.Build();
    host.Run();
    
    await Task.Delay(-1); 
}
catch (Exception exception)
{
    Console.WriteLine("Exception:" + exception.ToString());
}