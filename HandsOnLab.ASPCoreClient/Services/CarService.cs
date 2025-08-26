using System.Net;
using System.Net.Http.Json;
using HandsOnLab.ASPCoreClient.Models;

public class CarService : ICarService
{
    private readonly HttpClient _http;
    public CarService(HttpClient http) => _http = http;

    public async Task<List<Car>> GetAllAsync() =>
        await _http.GetFromJsonAsync<List<Car>>("api/Car") ?? [];

    public async Task<Car?> GetByIdAsync(int id) =>
        await _http.GetFromJsonAsync<Car>($"api/Car/{id}");

    public async Task<Car> CreateAsync(CarInsert body)
    {
        var resp = await _http.PostAsJsonAsync("api/Car", body);
        resp.EnsureSuccessStatusCode();
        var created = await resp.Content.ReadFromJsonAsync<Car>();
        return created!;
    }

    public async Task<Car> UpdateAsync(int id, CarInsert body)
    {
        var resp = await _http.PutAsJsonAsync($"api/Car/{id}", body);
        resp.EnsureSuccessStatusCode();
        var updated = await resp.Content.ReadFromJsonAsync<Car>();
        return updated!;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var resp = await _http.DeleteAsync($"api/Car/{id}");
        return resp.StatusCode == HttpStatusCode.NoContent || resp.IsSuccessStatusCode;
    }
}
