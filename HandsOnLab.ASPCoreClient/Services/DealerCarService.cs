using System.Net.Http.Json;
using HandsOnLab.ASPCoreClient.Models;

public class DealerCarService : IDealerCarService
{
    private readonly HttpClient _http;
    public DealerCarService(HttpClient http) => _http = http;

    public async Task<List<DealerCar>> GetAllAsync() =>
        await _http.GetFromJsonAsync<List<DealerCar>>("api/DealerCar") ?? [];

    public async Task<List<DealerCar>> GetByDealerAsync(int dealerId) =>
        await _http.GetFromJsonAsync<List<DealerCar>>($"api/DealerCar/by-dealer/{dealerId}") ?? [];
}
