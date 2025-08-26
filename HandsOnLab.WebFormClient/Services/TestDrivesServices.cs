using HandsOnLab.WebFormClient.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;

namespace HandsOnLab.WebFormClient.Servives
{
    public class TestDrivesServices
    {
        private readonly HttpClient httpClient;

        public TestDrivesServices(string token = "")
        {
            httpClient = new HttpClient
            {
                BaseAddress = new Uri("https://localhost:7278")
            };

            if (!string.IsNullOrWhiteSpace(token))
            {
                httpClient.DefaultRequestHeaders.Authorization =
                    new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
            }
        }

        public async Task<TestDrive> CreateTestDrive(TestDriveInsert payload)
        {
            try
            {
                // Jangan kirim property yang null
                var settings = new JsonSerializerSettings
                {
                    NullValueHandling = NullValueHandling.Ignore
                };

                var json = JsonConvert.SerializeObject(payload, settings);
                var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");

                var resp = await httpClient.PostAsync("/api/TestDrive", content);
                var body = await resp.Content.ReadAsStringAsync();

                if (!resp.IsSuccessStatusCode)
                    throw new Exception($"POST /api/TestDrive gagal ({(int)resp.StatusCode} {resp.ReasonPhrase}) body: {body}");

                // Deserialisasi ke model yang sudah nullable
                return JsonConvert.DeserializeObject<TestDrive>(body);
            }
            catch (Exception ex)
            {
                throw new Exception("Error creating test drive: " + ex.Message);
            }
        }

        // Kalau kamu punya method lain, biarkan seperti sebelumnya…
        public async Task<List<TestDrive>> GetByDealer(int dealerId)
        {
            var resp = await httpClient.GetAsync($"/api/TestDrive/by-dealer/{dealerId}");
            var body = await resp.Content.ReadAsStringAsync();

            if (!resp.IsSuccessStatusCode)
                throw new Exception($"GET /api/TestDrive/by-dealer/{dealerId} gagal: {body}");

            return JsonConvert.DeserializeObject<List<TestDrive>>(body);
        }
    }
}
