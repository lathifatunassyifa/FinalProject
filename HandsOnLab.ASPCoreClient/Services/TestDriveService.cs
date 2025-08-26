using System.Net;
using System.Net.Http.Json;
using HandsOnLab.ASPCoreClient.Models;

public class TestDriveService : ITestDriveService
{
    private readonly HttpClient _http;
    public TestDriveService(HttpClient http) => _http = http;

    public async Task<List<TestDrive>> GetAllAsync() =>
        await _http.GetFromJsonAsync<List<TestDrive>>("api/TestDrive") ?? [];

    public async Task<TestDrive?> GetByIdAsync(int id) =>
        await _http.GetFromJsonAsync<TestDrive>($"api/TestDrive/{id}");

    public async Task<TestDrive> CreateAsync(TestDriveInsert body)
    {
        var resp = await _http.PostAsJsonAsync("api/TestDrive", body);
        resp.EnsureSuccessStatusCode();
        var created = await resp.Content.ReadFromJsonAsync<TestDrive>();
        return created!;
    }

    public async Task<TestDrive> UpdateAsync(int id, TestDrive body)
    {
        // Partial update sesuai TestDriveUpdateDTO (API)
        var payload = new
        {
            dealerCarId = body.DealerCarId,
            guestId = body.GuestId,
            salesPersonId = body.SalesPersonId,
            scheduledAt = body.ScheduledAt,
            feedback = body.Feedback
        };
        var resp = await _http.PutAsJsonAsync($"api/TestDrive/{id}", payload);
        resp.EnsureSuccessStatusCode();
        var updated = await resp.Content.ReadFromJsonAsync<TestDrive>();
        return updated!;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var resp = await _http.DeleteAsync($"api/TestDrive/{id}");
        return resp.StatusCode == HttpStatusCode.NoContent || resp.IsSuccessStatusCode;
    }
}
