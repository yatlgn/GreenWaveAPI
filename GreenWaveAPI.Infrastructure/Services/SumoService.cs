using GreenWaveAPI.Application.DTOs;
using GreenWaveAPI.Application.Interfaces;
using System.Net.Http.Json;

public class SumoService : ISumoService
{
    private readonly HttpClient _httpClient;

    public SumoService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task SendToSumoAsync(SumoTrafficDto data)
    {
        var response = await _httpClient.PostAsJsonAsync(
            "http://localhost:5001/sumo/update",   // Python bridge endpoint
            data);

        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content.ReadAsStringAsync();
            throw new Exception($"SUMO error: {error}");
        }
    }
}
