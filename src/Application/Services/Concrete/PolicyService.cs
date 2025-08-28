using Application.CQRS.Commands.CreatePolicy;
using Application.CQRS.Commands.UpdateUser;
using Application.CQRS.Queries.GetPassportByGuid;
using Application.CQRS.Queries.GetVRCByGuid;
using Application.Services.Abstractions;
using Domain.Models.Entities;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Application.Services.Concrete;

public class PolicyService : IPolicyService
{
    private readonly IMediator _mediator;
    private readonly IPdfService _pdfService;
    private readonly IAiChatService _aiChatService;
    private readonly ILoggingService _loggingService;
    private readonly ILogger<PolicyService> _logger;

    public PolicyService(IMediator mediator, IPdfService pdfService, IAiChatService aiChatService, ILoggingService loggingService, ILogger<PolicyService> logger)
    {
        _mediator = mediator;
        _pdfService = pdfService;
        _aiChatService = aiChatService;
        _loggingService = loggingService;
        _logger = logger;
    }

    public async Task<byte[]> GeneratePdfAsync(User user)
    {
        try
        {
            
            var passport = await _mediator.Send(new GetPassportByGuidQuery(user.PassportId));
            var vrc = await _mediator.Send(new GetVRCByGuidQuery(user.VRCId));
            
          
            var textForPolicy = await _aiChatService.GeneratePolicyTextAsync(passport, vrc);
            
            
            var generatedPdf = await _pdfService.GeneratePolicyAsync(textForPolicy);
            
           
            var generatedPdfPath = await _pdfService.SavePolicyPdfAsync(user.ChatId, generatedPdf);
            
          
            var policy = new Policy
            {
                UserId = user.Id,
                PolicyNumber = GeneratePolicyNumber(),
                Status = "Issued", 
                FilePath = generatedPdfPath,
                IssueDate = DateTime.UtcNow,
                ExpiryDate = DateTime.UtcNow.AddDays(7), 
                Price = 100.00m 
            };
            
          
            var policyId = await _mediator.Send(new CreatePolicyCommand(policy));
            
     
            user.PdfPath = generatedPdfPath;
            await _mediator.Send(new UpdateUserCommand(user));
            
        
            await _loggingService.LogPolicyEventAsync(policyId, "Issued", $"Policy {policy.PolicyNumber} successfully issued for user {user.ChatId}");
            
            return generatedPdf;
        }
        catch (Exception ex)
        {
            
            var failedPolicy = new Policy
            {
                UserId = user.Id,
                PolicyNumber = GeneratePolicyNumber(),
                Status = "Failed", 
                FilePath = null,
                IssueDate = DateTime.UtcNow,
                ExpiryDate = DateTime.UtcNow.AddDays(7),
                Price = 100.00m
            };
            
            try
            {
                var policyId = await _mediator.Send(new CreatePolicyCommand(failedPolicy));
                await _loggingService.LogPolicyEventAsync(policyId, "Failed", $"Policy generation failed for user {user.ChatId}: {ex.Message}");
            }
            catch (Exception logEx)
            {
                
                _logger.LogError(logEx, "Failed to log policy failure to database for user {ChatId}", user.ChatId);
            }
            
            throw; 
        }
    }
    
    private string GeneratePolicyNumber()
    {
     
        return $"POL-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString().Substring(0, 8).ToUpper()}";
    }
}