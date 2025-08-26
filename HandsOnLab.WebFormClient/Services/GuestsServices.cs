using HandsOnLab.WebFormClient.Models;
using Newtonsoft.Json;
using System;
using System.Configuration;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace HandsOnLab.WebFormClient.Servives
{
    public class GuestsServices
    {
        private readonly HttpClient httpClient;

        public GuestsServices(string token = "")
        {
            var baseUrl = ConfigurationManager.AppSettings["ApiBaseUrl"];
            if (string.IsNullOrWhiteSpace(baseUrl))
                throw new InvalidOperationException("AppSettings 'ApiBaseUrl' belum di-set di Web.config");

            // DEV only: skip HTTPS cert validation if needed
            var handler = new HttpClientHandler();
            handler.ServerCertificateCustomValidationCallback = (msg, cert, chain, errors) => true;

            httpClient = new HttpClient(handler);
            httpClient.BaseAddress = new Uri(baseUrl);
            if (!string.IsNullOrEmpty(token))
                httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            httpClient.DefaultRequestHeaders.Accept.Clear();
            httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        }

        // Coba POST /api/Guest (singular). Kalau gagal, fallback ke /api/guests (plural).
        public async Task<Guest> InsertGuest(GuestInsert payload)
        {
            try
            {
                var json = JsonConvert.SerializeObject(payload);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var res = await httpClient.PostAsync("/api/Guest", content);
                var body = await res.Content.ReadAsStringAsync();
                if (!res.IsSuccessStatusCode)
                {
                    // fallback: plural
                    var res2 = await httpClient.PostAsync("/api/guests", content);
                    var body2 = await res2.Content.ReadAsStringAsync();

                    if (!res2.IsSuccessStatusCode)
                        throw new Exception(
                            $"POST /api/Guest gagal ({(int)res.StatusCode} {res.ReasonPhrase}) body: {body} || " +
                            $"POST /api/guests gagal ({(int)res2.StatusCode} {res2.ReasonPhrase}) body: {body2}");

                    return JsonConvert.DeserializeObject<Guest>(body2);
                }

                return JsonConvert.DeserializeObject<Guest>(body);
            }
            catch (HttpRequestException ex)
            {
                throw new Exception($"HTTP error saat insert guest: {ex.Message}");
            }
        }
    }
}
