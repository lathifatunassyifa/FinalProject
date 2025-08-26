using HandsOnLab.WebFormClient.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;

namespace HandsOnLab.WebFormClient.Servives
{
    public class DealerCarsServices
    {
        private readonly HttpClient httpClient;

        public DealerCarsServices(string token = "")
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

        // Sesuai Swagger: GET /api/DealerCar/by-car/{carId}
        public async Task<List<DealerCar>> GetDealerCarsByCar(int carId)
        {
            try
            {
                var res = await httpClient.GetAsync($"/api/DealerCar/by-car/{carId}");
                var body = await res.Content.ReadAsStringAsync();

                if (!res.IsSuccessStatusCode)
                    throw new Exception($"GET /api/DealerCar/by-car/{carId} gagal ({(int)res.StatusCode} {res.ReasonPhrase}) body: {body}");

                return JsonConvert.DeserializeObject<List<DealerCar>>(body);
            }
            catch (HttpRequestException ex)
            {
                throw new Exception($"HTTP error saat ambil dealerCar by car: {ex.Message}");
            }
        }
    }
}
