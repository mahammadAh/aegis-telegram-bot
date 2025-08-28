using Application.Services.Abstractions;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Telegram.Bot;
using Telegram.Bot.Exceptions;
using Telegram.Bot.Polling;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;
using Telegram.Bot.Types.ReplyMarkups;
using User = Domain.Models.Entities.User;


namespace Bot.Services;

public class TelegramBot : IHostedService
{
    private readonly ITelegramBotClient _botClient;
    private readonly IAiChatService _aiChatService;
    private readonly ILogger<TelegramBot> _logger;
    private readonly IPhotoService _photoService;
    private readonly IUserService _userService;
    private readonly IPolicyService _policyService;
    private readonly IAdminService _adminService;
    private readonly ILoggingService _loggingService;
    private User currentUser;
    
    
    public TelegramBot(
        ITelegramBotClient botClient, 
        IAiChatService openAiService, 
        ILogger<TelegramBot> logger, 
        IPhotoService photoService, 
        IUserService userService, 
        IPolicyService policyService,
        IAdminService adminService,
        ILoggingService loggingService)
    {
        _botClient = botClient;
        _aiChatService = openAiService;
        _logger = logger;
        _photoService = photoService;
        _userService = userService;
        _policyService = policyService;
        _adminService = adminService;
        _loggingService = loggingService;
    }
    
    public Task StartAsync(CancellationToken cancellationToken)
    {
        
        var receiverOptions = new ReceiverOptions
        {
            AllowedUpdates = Array.Empty<UpdateType>() 
        };
        
        _botClient.StartReceiving(
            HandleUpdateAsync,
            HandleErrorAsync,
            receiverOptions,
            cancellationToken
        );

        _logger.LogInformation("Telegram Bot started!");
        return Task.CompletedTask;
    }

    public Task StopAsync(CancellationToken cancellationToken)
    {
        _logger.LogInformation("Telegram Bot stopped!");
        return Task.CompletedTask;
    }
    
    private async Task HandleUpdateAsync(ITelegramBotClient botClient, Update update, CancellationToken ct)
    {
        try
        {
            if (update.Message != null && update.Message.Chat != null)
            {
                currentUser = await _userService.GetOrCreateUserAsync(update.Message.Chat.Id);

                if (update.Message.Text != null)
                {
                    await HandleTextMessageAsync(botClient, update.Message.Text, ct);
                }
                else if (update.Message.Photo != null)
                {
                    await HandlePhotoMessageAsync(botClient, update.Message.Photo, ct);
                }
            }
            else if (update.CallbackQuery != null && update.Type == UpdateType.CallbackQuery)
            {
                currentUser = await _userService.GetOrCreateUserAsync(update.CallbackQuery.Message.Chat.Id);
                await HandleCallbackQueryAsync(botClient, update.CallbackQuery, ct);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error handling update: {Message}", ex.Message);
            await _loggingService.LogErrorAsync(
                currentUser?.Id, 
                ex.Message, 
                ex.StackTrace, 
                ex.GetType().Name, 
                "TelegramBot.HandleUpdateAsync");
            
      
            if (currentUser != null)
            {
                await botClient.SendMessage(
                    chatId: currentUser.ChatId,
                    text: "Sorry, something went wrong. Please try again or contact support.",
                    cancellationToken: ct);
            }
        }
    }

    private async Task HandleTextMessageAsync(ITelegramBotClient botClient, string messageText, CancellationToken ct)
    {
    
        if (await _adminService.IsAdminAsync(currentUser.ChatId))
        {
            var adminResponse = await HandleAdminCommandsAsync(messageText);
            if (!string.IsNullOrEmpty(adminResponse))
            {
                await botClient.SendMessage(
                    chatId: currentUser.ChatId,
                    text: adminResponse,
                    cancellationToken: ct);
                return;
            }
        }

        // Handle regular user commands
        switch (messageText.ToLower().Trim())
        {
            case "/start":
                await HandleStartCommandAsync(botClient, ct);
                break;
            case "/cancel":
                await HandleCancelCommandAsync(botClient, ct);
                break;
            case "/resendpolicy":
                await HandleResendPolicyCommandAsync(botClient, ct);
                break;
            case "ready":
                await HandleReadyCommandAsync(botClient, ct);
                break;
            default:
                await HandleGeneralMessageAsync(botClient, messageText, ct);
                break;
        }
    }

    private async Task HandleStartCommandAsync(ITelegramBotClient botClient, CancellationToken ct)
    {
        await _userService.UpdateUserStateCommand(currentUser,"None");
        await _loggingService.LogAuditAsync(currentUser.Id, "StartCommand", "User started the bot", "None", "None");
        
        var answer = """
                     Hi! I'm Aegis — your smart car insurance assistant 🛡️

                     Here's how it works:
                     1️⃣ Upload a photo of your passport  
                     2️⃣ Upload a photo of your vehicle registration certificate  
                     3️⃣ Review and confirm the extracted data  
                     4️⃣ Receive your insurance policy in PDF format — only $100

                     Type Ready to begin!
                     """;

        await botClient.SendMessage(
            chatId: currentUser.ChatId,
            text: answer,
            cancellationToken: ct);
    }

    private async Task HandleCancelCommandAsync(ITelegramBotClient botClient, CancellationToken ct)
    {
        var oldState = currentUser.State;
        await _userService.UpdateUserStateCommand(currentUser, "None");
        await _loggingService.LogAuditAsync(currentUser.Id, "CancelCommand", "User cancelled the process", oldState, "None");
        
        await botClient.SendMessage(
            chatId: currentUser.ChatId,
            text: "Process cancelled. Type /start to begin again.",
            cancellationToken: ct);
    }

    private async Task HandleResendPolicyCommandAsync(ITelegramBotClient botClient, CancellationToken ct)
    {
        if (string.IsNullOrEmpty(currentUser.PdfPath))
        {
            await botClient.SendMessage(
                chatId: currentUser.ChatId,
                text: "No policy found. Please complete the process first.",
                cancellationToken: ct);
            return;
        }

        try
        {
            var pdfBytes = await _policyService.GeneratePdfAsync(currentUser);
            using MemoryStream memoryStream = new MemoryStream(pdfBytes);
            var inputFile = new InputFileStream(memoryStream, "insurance_policy.pdf");
            
            await botClient.SendDocument(
                chatId: currentUser.ChatId,
                document: inputFile,
                caption: "📄 Your insurance policy (resent)",
                cancellationToken: ct);
            
            await _loggingService.LogAuditAsync(currentUser.Id, "ResendPolicy", "Policy resent to user", currentUser.State, currentUser.State);
        }
        catch (Exception ex)
        {
            await botClient.SendMessage(
                chatId: currentUser.ChatId,
                text: "Sorry, couldn't resend the policy. Please contact support.",
                cancellationToken: ct);
        }
    }

    private async Task HandleReadyCommandAsync(ITelegramBotClient botClient, CancellationToken ct)
    {
        
        await _userService.UpdateUserStateCommand(currentUser, "AwaitingPassport");
        
        var answer = "Please upload a photo of your passport.";
        await botClient.SendMessage(
            chatId: currentUser.ChatId,
            text: answer,
            cancellationToken: ct);
    }

    private async Task HandleGeneralMessageAsync(ITelegramBotClient botClient, string messageText, CancellationToken ct)
    {
        var answer = await _aiChatService.AskAsync(messageText, currentUser.Id);
        await botClient.SendMessage(
            chatId: currentUser.ChatId,
            text: answer,
            cancellationToken: ct);
    }

    private async Task<string> HandleAdminCommandsAsync(string messageText)
    {
        switch (messageText.ToLower().Trim())
        {
            case "/summary":
                return await _adminService.GetPolicySummaryAsync();
            case "/failed":
                return await _adminService.GetFailedPoliciesLogAsync();
            case "/status":
                return await _adminService.GetSystemStatusAsync();
            default:
                return string.Empty;
        }
    }

    private async Task HandlePhotoMessageAsync(ITelegramBotClient botClient, PhotoSize[] photos, CancellationToken ct)
    {
        try
        {
            var largestPhoto = photos.OrderByDescending(p => p.FileSize).FirstOrDefault();
            var file = await botClient.GetFile(largestPhoto.FileId, cancellationToken: ct);
            byte[] fileBytes;
            
            using (var memoryStream = new MemoryStream())
            {
                await botClient.DownloadFile(file.FilePath, memoryStream);
                fileBytes = memoryStream.ToArray();
            }

            await _photoService.UploadPhotoAsync(currentUser, fileBytes);
            var answer = await _photoService.ExtractDataFromPhotoAsync(currentUser);

            var keyboard = new InlineKeyboardMarkup(new[]
            {
                new[]
                {
                    InlineKeyboardButton.WithCallbackData("✅ Confirm", "confirm_data"),
                    InlineKeyboardButton.WithCallbackData("🔄 Re-upload", "retry_upload")
                }
            });

            await botClient.SendMessage(
                chatId: currentUser.ChatId,
                text: $"{answer}\n\n📌Please confirm the information above.\n",
                replyMarkup: keyboard,
                cancellationToken: ct);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing photo: {Message}", ex.Message);
            await botClient.SendMessage(
                chatId: currentUser.ChatId,
                text: "Sorry, there was an error processing your photo. Please try again.",
                cancellationToken: ct);
        }
    }

    private async Task HandleCallbackQueryAsync(ITelegramBotClient botClient, CallbackQuery callbackQuery, CancellationToken ct)
    {
        var data = callbackQuery.Data;

        try
        {
            switch (data)
            {
                case "confirm_data":
                    await HandleConfirmDataAsync(botClient, ct);
                    break;
                case "retry_upload":
                    await HandleRetryUploadAsync(botClient, ct);
                    break;
                case "confirm_price":
                    await HandleConfirmPriceAsync(botClient, ct);
                    break;
                case "decline_price":
                    await HandleDeclinePriceAsync(botClient, ct);
                    break;
            }

        
            await botClient.AnswerCallbackQueryAsync(callbackQuery.Id, cancellationToken: ct);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error handling callback query: {Message}", ex.Message);
            await botClient.AnswerCallbackQueryAsync(callbackQuery.Id, "Error occurred", cancellationToken: ct);
        }
    }

    private async Task HandleConfirmDataAsync(ITelegramBotClient botClient, CancellationToken ct)
    {
        var answer = await _photoService.ConfirmPhoto(currentUser);
        await _loggingService.LogAuditAsync(currentUser.Id, "DataConfirmed", "User confirmed extracted data", currentUser.State, "DataConfirmed");

        if (currentUser.State == "AwaitingVehicle")
        {
            await botClient.SendMessage(
                chatId: currentUser.ChatId,
                text: answer,
                cancellationToken: ct);
        }
        else if (currentUser.State == "AwaitingConfirmationPrice")
        {
            await botClient.SendMessage(
                chatId: currentUser.ChatId,
                text: answer,
                replyMarkup: new InlineKeyboardMarkup(new[]
                {
                    new[]
                    {
                        InlineKeyboardButton.WithCallbackData("✅ Yes", "confirm_price"),
                        InlineKeyboardButton.WithCallbackData("❌ No", "decline_price")
                    }
                }),
                cancellationToken: ct);
        }
    }

    private async Task HandleRetryUploadAsync(ITelegramBotClient botClient, CancellationToken ct)
    {
        var answer = await _photoService.RetryUploadPhoto(currentUser);
        await _loggingService.LogAuditAsync(currentUser.Id, "RetryUpload", "User requested to re-upload document", currentUser.State, currentUser.State);
        
        await botClient.SendMessage(
            chatId: currentUser.ChatId,
            text: answer,
            cancellationToken: ct);
    }

    private async Task HandleConfirmPriceAsync(ITelegramBotClient botClient, CancellationToken ct)
    {
        try
        {
            var pdfBytes = await _policyService.GeneratePdfAsync(currentUser);
            using MemoryStream memoryStream = new MemoryStream(pdfBytes);
            var inputFile = new InputFileStream(memoryStream, "insurance_policy.pdf");
            
            await _userService.UpdateUserStateCommand(currentUser, "PriceConfirmed");
            
            await botClient.SendDocument(
                chatId: currentUser.ChatId,
                document: inputFile,
                caption: "📄 Your insurance policy is ready!",
                cancellationToken: ct);
            
            await _loggingService.LogAuditAsync(currentUser.Id, "PolicyIssued", "Policy successfully issued", currentUser.State, "Completed");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error generating policy: {Message}", ex.Message);
            await _loggingService.LogErrorAsync(currentUser.Id, ex.Message, ex.StackTrace, ex.GetType().Name, "PolicyGeneration");
            
            await botClient.SendMessage(
                chatId: currentUser.ChatId,
                text: "Sorry, there was an error generating your policy. Please try again.",
                cancellationToken: ct);
        }
    }

    private async Task HandleDeclinePriceAsync(ITelegramBotClient botClient, CancellationToken ct)
    {
        await botClient.SendMessage(
            chatId: currentUser.ChatId,
            text: "The price is fixed at $100. If you change your mind, just start again with /start.",
            cancellationToken: ct);
        
        await _loggingService.LogAuditAsync(currentUser.Id, "PriceDeclined", "User declined the fixed price", currentUser.State, "Cancelled");
    }
    
    private Task HandleErrorAsync(ITelegramBotClient botClient, Exception exception, CancellationToken ct)
    {
        string errorMessage;

        if (exception is ApiRequestException apiEx)
        {
            errorMessage = $"Telegram API Error:\n[{apiEx.ErrorCode}] {apiEx.Message}";
        }
        else
        {
            errorMessage = exception.ToString();
        }
        
        _logger.LogError(errorMessage);
        return Task.CompletedTask;
    }
}