using System.Net;
using System.Net.Http.Json;
using HandsOnLab.ASPCoreClient.Models;

public class GuestService : IGuestService
{
    private readonly HttpClient _http;
    public GuestService(HttpClient http) => _http = http;

    public async Task<List<Guest>> GetAllAsync() =>
        await _http.GetFromJsonAsync<List<Guest>>("api/Guest") ?? [];

    public async Task<Guest?> GetByIdAsync(int id) =>
        await _http.GetFromJsonAsync<Guest>($"api/Guest/{id}");

    public async Task<Guest> CreateAsync(GuestInsert body)
    {
        var resp = await _http.PostAsJsonAsync("api/Guest", body);
        if (!resp.IsSuccessStatusCode)
        {
            var error = await resp.Content.ReadAsStringAsync();
            throw new Exception($"API Error: {resp.StatusCode} - {error}");
        }
        var created = await resp.Content.ReadFromJsonAsync<Guest>();
        return created!;
    }

    public async Task<Guest> UpdateAsync(int id, Guest body)
    {
        var payload = new
        {
            guestId = body.GuestId == 0 ? id : body.GuestId,
            fullName = body.FullName,
            phone = body.Phone,
            email = body.Email,
            notes = body.Notes
        };

        var resp = await _http.PutAsJsonAsync($"api/Guest/{id}", payload);
        if (!resp.IsSuccessStatusCode)
        {
            var error = await resp.Content.ReadAsStringAsync();
            throw new Exception($"API Error: {resp.StatusCode} - {error}");
        }
        var updated = await resp.Content.ReadFromJsonAsync<Guest>();
        return updated!;
    }


    public async Task<bool> DeleteAsync(int id)
    {
        var resp = await _http.DeleteAsync($"api/Guest/{id}");
        return resp.StatusCode == HttpStatusCode.NoContent || resp.IsSuccessStatusCode;
    }
}
