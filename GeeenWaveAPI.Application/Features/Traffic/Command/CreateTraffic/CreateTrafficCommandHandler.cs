using GreenWaveAPI.Application.DTOs;
using GreenWaveAPI.Application.Interfaces;
using MediatR;

namespace GreenWaveAPI.Application.Features.Traffic.Commands;

public class CreateTrafficCommandHandler
    : IRequestHandler<CreateTrafficCommandRequest, Unit>
{


    private readonly IFileService _fileService;
    private readonly ISumoService _sumoService;

    public CreateTrafficCommandHandler(
        IFileService fileService,
        ISumoService sumoService)
    {
        _fileService = fileService;
        _sumoService = sumoService;
    }

    public async Task<Unit> Handle(
        CreateTrafficCommandRequest request,
        CancellationToken cancellationToken)
    {
        var receivedTime = DateTime.UtcNow;

        var sumoDto = new SumoTrafficDto
        {
            ReceivedTime = receivedTime,
            SavedTime = null,
            JunctionId = request.JunctionId,
            Roads = request.Roads.Select(r => new SumoRoadDto
            {
                RoadId = r.RoadId,
                CongestionScore = r.CongestionScore,
                Ambulance = r.Ambulance
            }).ToList()
        };

        await _fileService.SaveJsonAsync(sumoDto);

        try
        {
            await _sumoService.SendToSumoAsync(sumoDto);

            sumoDto.SavedTime = DateTime.UtcNow;

            await _fileService.SaveJsonAsync(sumoDto);
        }
        catch (Exception)
        {
            throw; 
        }

        return Unit.Value;
    }
}
