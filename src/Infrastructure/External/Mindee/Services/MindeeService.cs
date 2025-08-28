using Application.Services.Abstractions;
using Domain.Models.Entities;
using Domain.Options;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Mindee;
using Mindee.Http;
using Mindee.Input;
using Mindee.Product.Generated;
using Mindee.Product.Passport;

public class MindeeService : IOcrService
{
    private readonly MindeeClient _mindeeClient;
    private readonly ILogger<MindeeService> _logger;
    
    
    public MindeeService(IOptions<MindeeOptions> mindeeOptions , ILogger<MindeeService> logger)
    {
        _mindeeClient = new MindeeClient(mindeeOptions.Value.ApiKey);
        _logger = logger;
    }
    
    
    public async Task<Passport> ExtractDataFromPassportAsync(string filePath)
    {

            var inputSource = new LocalInputSource(filePath);
            var response = await _mindeeClient.ParseAsync<PassportV1>(inputSource);

            var prediction = response.Document?.Inference?.Prediction;

            return new Passport
            {
                GivenNames = prediction?.GivenNames[0]?.Value,
                Surname = prediction?.Surname?.Value,
                DateOfBirth = prediction?.BirthDate?.Value,
                PlaceOfBirth = prediction?.BirthPlace?.Value,
                Gender = prediction?.Gender?.Value,
                IdNumber = prediction?.IdNumber?.Value,
                CountryCode = prediction?.Country?.Value,
                DateOfIssue = prediction?.IssuanceDate?.Value,
                ExpiryDate = prediction?.ExpiryDate?.Value,
            };
            
    }

    public async Task<VRC> ExtractDataFromVRCAsync(string filePath)
    {

            CustomEndpoint endpoint = new CustomEndpoint(
                endpointName: "aegis_vrc",
                accountName: "Mahammadah",
                version: "1"
            );
            
            var inputSource = new LocalInputSource(filePath);
            var response = await _mindeeClient.EnqueueAndParseAsync<GeneratedV1>(inputSource,endpoint);
            
            var fields = response.Document.Inference.Prediction.Fields;

            return new VRC
            {
                FullName = fields["full_name"]?.AsStringField()?.Value,
                ManufactureDate = fields["manufacture_date"]?.AsDateField()?.Value,
                VIN = fields["vehicle_identification_number"]?.AsStringField()?.Value
            };
    }
}