using HandsOnLab.WebFormClient.Models;
using Newtonsoft.Json;
using System;
using System.Configuration;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;

namespace HandsOnLab.WebFormClient.Servives
{
    public class DealersServices
    {
        private readonly HttpClient httpClient;

        public DealersServices(string token = "")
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

        // Sesuai Swagger: GET /api/Dealer/{id}
        public async Task<Dealer> GetDealer(int dealerId)
        {
            try
            {
                var res = await httpClient.GetAsync($"/api/Dealer/{dealerId}");
                var body = await res.Content.ReadAsStringAsync();

                if (!res.IsSuccessStatusCode)
                    throw new Exception($"GET /api/Dealer/{dealerId} gagal ({(int)res.StatusCode} {res.ReasonPhrase}) body: {body}");

                return JsonConvert.DeserializeObject<Dealer>(body);
            }
            catch (HttpRequestException ex)
            {
                throw new Exception($"HTTP error saat ambil dealer: {ex.Message}");
            }
        }
    }
}
