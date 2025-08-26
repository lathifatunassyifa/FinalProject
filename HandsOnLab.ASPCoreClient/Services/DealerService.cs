using System.Net.Http.Json;
using HandsOnLab.ASPCoreClient.Models;

public class DealerService : IDealerService
{
    private readonly HttpClient _http;
    public DealerService(HttpClient http) => _http = http;

    public async Task<List<Dealer>> GetAllAsync() =>
        await _http.GetFromJsonAsync<List<Dealer>>("api/Dealer") ?? [];
}
