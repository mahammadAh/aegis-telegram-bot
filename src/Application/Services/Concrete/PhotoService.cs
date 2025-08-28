using Application.CQRS.Commands.UpdateUser;
using Application.CQRS.Queries.GetPassportByGuid;
using Application.Formatting;
using Application.Services.Abstractions;
using Domain.IRepositories;
using Domain.Models.Entities;
using MediatR;

namespace Application.Services.Concrete;

public class PhotoService : IPhotoService
{
    private readonly IMediator _mediator;
    private readonly IOcrService _ocrService;
    private readonly IPassportService _passportService;
    private readonly IVRCService _vrcService;

    public PhotoService(IMediator mediator, IOcrService ocrService , IPassportService passportService, IVRCService vrcService)
    {
        _mediator = mediator;
        _ocrService = ocrService;
        _passportService = passportService;
        _vrcService = vrcService;
    }

    

    public async Task UploadPhotoAsync(User user, byte[] fileBytes)
    {

        var uploadsDir = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads");

        if (!Directory.Exists(uploadsDir))
        {
            Directory.CreateDirectory(uploadsDir);
        }

        var fileName = $"{user.ChatId}_{user.State}.jpg";
        var filePath = Path.Combine(uploadsDir, fileName);

        await using (var fileStream = new FileStream(filePath, FileMode.Create))
        {
            await fileStream.WriteAsync(fileBytes);
        }

        if (user.State == "AwaitingPassport")
        {
            user.State = "PassportReceived";
            user.PassportFilePath = filePath;

            await _mediator.Send(new UpdateUserCommand(user));
            
        }
        else if (user.State == "AwaitingVehicle")
        {

            user.State = "VehicleReceived";
            user.VrcFilePath = filePath;

            await _mediator.Send(new UpdateUserCommand(user));
        }



    }


    public async Task<string> ExtractDataFromPhotoAsync(User user)
    {
        string result = String.Empty;

        if (user.State == "PassportReceived")
        {
            var passport = await _ocrService.ExtractDataFromPassportAsync(user.PassportFilePath);
            await _passportService.AddUserPassport(user, passport);
            
            result = DocumentDataFormatter.FormatPassport(passport);
            
        }
        else if (user.State == "VehicleReceived")
        {
            var VRC = await _ocrService.ExtractDataFromVRCAsync(user.VrcFilePath);
            await _vrcService.AddUserVRC(user, VRC);
            result = DocumentDataFormatter.FormatVRC(VRC);

        }

        
        return result;
    }
    
    public async Task<string> ConfirmPhoto(User user)
    {
        
        string result = string.Empty;
        if (user.State == "PassportReceived")
        {
            user.State = "AwaitingVehicle";
            await _mediator.Send(new UpdateUserCommand(user));
            
            
            
            result =  "\u2705 Got your passport! Now send me a photo of your vehicle registration \ud83d\ude97\n";
        }
        else if (user.State == "VehicleReceived")
        {
            
            user.State = "AwaitingConfirmationPrice";
            
            await _mediator.Send(new UpdateUserCommand(user));
            result =  "Thank you! Your documents have been confirmed.\n The insurance policy costs $100. Do you want to proceed?";
            
        }
        return result;
    }
    
    public async Task<string> RetryUploadPhoto(User user)
    {
        string result = string.Empty;
        if (user.State == "PassportReceived")
        {
            user.State = "AwaitingPassport";
            await _mediator.Send(new UpdateUserCommand(user));
            result =  "\ud83d\udd04 Let's try again.\n Please send a clear photo of your passport \ud83d\udcc4";
        }
        else if (user.State == "VehicleReceived")
        {
            user.State = "AwaitingVehicle";
            await _mediator.Send(new UpdateUserCommand(user));
            result = "\ud83d\udd04 Let's try again.\n Please send a clear photo of your VRC \ud83d\udcc4";
        }
        return result;
    }
    
    

}