using Application.Services;
using Application.Services.Abstractions;
using Domain.Models.Entities;
using Domain.Options;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using OpenAI;
using OpenAI.Chat;
using Serilog.Core;


public class OpenAiService : IAiChatService
{
    private readonly OpenAIClient _openAiClient;
    private readonly ILogger<MindeeService> _logger;
    private readonly ILoggingService _loggingService;
    
    
    public OpenAiService(IOptions<OpenAiOptions> options, ILogger<MindeeService> logger, ILoggingService loggingService)
    {
        _openAiClient =  new OpenAIClient(options.Value.ApiKey);
        _logger = logger;
        _loggingService = loggingService;
    }

    public async Task<string> AskAsync(string prompt)
    {
        return await AskAsync(prompt, null);
    }

    public async Task<string> AskAsync(string prompt, Guid? userId = null)
    {
            var chatRequest = new ChatRequest(
                model: "gpt-3.5-turbo",
                messages: new List<Message>
                {
                    new Message(Role.System, 
                        """
                        You are a helpful and professional assistant working in a Telegram bot for car insurance.
                        Your job is to explain how the process works, answer frequently asked questions, and guide users.
                        
                        Important rules:
                        - The fixed price is always $100
                        - Users must upload a passport photo and a vehicle registration certificate
                        - The policy is generated in PDF and sent to them immediately after confirmation
                        - The policy expires after 7 days
                        - Do not mention that you are an AI. Act like a real assistant.
                        - Be brief, clear, and friendly.
                        """),
                    new Message(Role.User, prompt)
                }
            );
            
            var response = await _openAiClient.ChatEndpoint.GetCompletionAsync(chatRequest);
            var answer = response.FirstChoice.Message.Content.GetString();
            
            // Log the conversation if userId is provided
            if (userId.HasValue)
            {
                await _loggingService.LogConversationAsync(
                    userId.Value, 
                    prompt, 
                    answer ?? "No response", 
                    "gpt-3.5-turbo", 
                    response.Usage?.TotalTokens);
            }
            
            return answer ?? "Sorry, I didn't understand that.";
    }
    
    
    public async Task<string> GeneratePolicyTextAsync(Passport passport, VRC vrc)
    {
        var prompt = $"""
                      You are a virtual car insurance assistant. Generate a professional message (250–300 words) confirming that a car insurance policy has been successfully issued.

                      Context:
                      - Full Name: {passport.GivenNames} {passport.Surname}
                      - Date of Birth: {passport.DateOfBirth}
                      - Gender: {passport.Gender}
                      - Passport Number: {passport.IdNumber}
                      - Vehicle VIN: {vrc.VIN}
                      - Manufacture Date: {vrc.ManufactureDate}

                      Requirements:
                      - Start with "Dear {passport.GivenNames} {passport.Surname},"
                      - Confirm that documents were received and processed
                      - Mention that the policy was issued at a fixed price of $100
                      - State that the policy is valid for 7 days from the issue date
                      - End with a thank you and sign as "Best regards, DICEUS Insurance Bot"
                      """;

        return await AskAsync(prompt);
    }

}