using Domain.Models.Entities;

namespace Application.Services.Abstractions;

public interface IPdfService
{
    Task<byte[]> GeneratePolicyAsync(string policyText);

    Task<string> SavePolicyPdfAsync(long chatId, byte[] pdfBytes);
}